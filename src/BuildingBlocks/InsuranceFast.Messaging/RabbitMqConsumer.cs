using InsuranceFast.Messaging.Interfaces;
using InsuranceFast.Shared.Wrapper;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace InsuranceFast.Messaging
{
    public abstract class RabbitMqConsumer : BackgroundService
    {
        private const int MaxRetry = 3;

        private readonly IRabbitMqConnection _connection;
        private readonly ILogger<RabbitMqConsumer> _logger;

        protected RabbitMqConsumer(IRabbitMqConnection connection, ILogger<RabbitMqConsumer> logger)
        {
            _connection = connection;
            _logger = logger;
        }

        protected abstract string QueueName { get; }
        protected abstract string RetryQueueName { get; }
        protected abstract string DeadLetterRoutingKey { get; }

        protected abstract Task<Result> HandleAsync(string message, CancellationToken ct);

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var connection = await _connection.GetConnectionAsync(stoppingToken);

            var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

            await channel.BasicQosAsync(
                prefetchSize: 0,
                prefetchCount: 1,
                global: false,
                cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (_, ea) =>
            {
                try
                {
                    var body = Encoding.UTF8.GetString(ea.Body.ToArray());

                    var result = await HandleAsync(body, stoppingToken);

                    if (!result.IsSuccess)
                    {
                        _logger.LogWarning("Falha ao processar mensagem da fila {Queue}. Erros: {Errors}", QueueName, string.Join(", ", result.Errors));
                        await RetryAsync(channel, ea, stoppingToken);
                        return;
                    }

                    await channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro ao processar mensagem");
                    await RetryAsync(channel, ea, stoppingToken);
                }
            };

            await channel.BasicConsumeAsync(QueueName, false, consumer, stoppingToken);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private int GetRetryCount(BasicDeliverEventArgs ea)
        {
            if (ea.BasicProperties.Headers is null)
                return 0;

            if (!ea.BasicProperties.Headers.TryGetValue("x-death", out var value))
                return 0;

            if (value is not IList<object> deaths)
                return 0;

            foreach (var item in deaths)
            {
                if (item is not Dictionary<string, object> death)
                    continue;

                if (!death.TryGetValue("queue", out var queueObj))
                {
                    continue;
                }

                var queue = Encoding.UTF8.GetString((byte[])queueObj);

                if (queue != RetryQueueName)
                {
                    continue;
                }

                if (!death.TryGetValue("count", out var count))
                {
                    return 0;
                }

                return Convert.ToInt32(count);
            }

            return 0;
        }

        private async Task RetryAsync(IChannel channel, BasicDeliverEventArgs ea, CancellationToken ct)
        {
            var retryCount = GetRetryCount(ea);

            if (retryCount >= MaxRetry)
            {
                await MoveToDeadLetterAsync(channel, ea, ct);
                await channel.BasicAckAsync(ea.DeliveryTag, false, ct);

                return;
            }

            await channel.BasicNackAsync(
                deliveryTag: ea.DeliveryTag,
                multiple: false,
                requeue: false,
                cancellationToken: ct);
        }

        private async Task MoveToDeadLetterAsync(IChannel channel, BasicDeliverEventArgs ea, CancellationToken ct)
        {
            var properties = new BasicProperties
            {
                ContentType = ea.BasicProperties.ContentType,
                ContentEncoding = ea.BasicProperties.ContentEncoding,
                CorrelationId = ea.BasicProperties.CorrelationId,
                MessageId = ea.BasicProperties.MessageId,
                Type = ea.BasicProperties.Type,
                AppId = ea.BasicProperties.AppId,
                DeliveryMode = ea.BasicProperties.DeliveryMode,
                Timestamp = ea.BasicProperties.Timestamp
            };

            if (ea.BasicProperties.Headers is not null)
            {
                properties.Headers = new Dictionary<string, object?>(ea.BasicProperties.Headers);
            }

            await channel.BasicPublishAsync(
                exchange: RabbitMqConstants.Exchange,
                routingKey: DeadLetterRoutingKey,
                mandatory: false,
                basicProperties: properties,
                body: ea.Body,
                cancellationToken: ct);
        }
    }
}
