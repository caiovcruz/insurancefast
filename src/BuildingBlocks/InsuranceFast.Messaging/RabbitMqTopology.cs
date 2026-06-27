using InsuranceFast.Messaging.Interfaces;
using RabbitMQ.Client;

namespace InsuranceFast.Messaging
{
    public sealed class RabbitMqTopology : IRabbitMqTopology
    {
        private readonly IRabbitMqConnection _connection;

        public RabbitMqTopology(IRabbitMqConnection connection)
        {
            _connection = connection;
        }

        public async Task ConfigureAsync(
            CancellationToken ct = default)
        {
            var connection = await _connection.GetConnectionAsync(ct);

            await using var channel = await connection.CreateChannelAsync(cancellationToken: ct);

            await ConfigureExchange(channel, ct);

            await ConfigurePropostaAprovada(channel, ct);
            await ConfigurePropostaRejeitada(channel, ct);

            await ConfigureContratacaoEfetuada(channel, ct);
        }

        private static Task ConfigureExchange(IChannel channel, CancellationToken ct)
        {
            return channel.ExchangeDeclareAsync(
                RabbitMqConstants.Exchange,
                RabbitMqConstants.ExchangeType,
                durable: true,
                autoDelete: false,
                cancellationToken: ct);
        }

        private static Task ConfigurePropostaAprovada(IChannel channel, CancellationToken ct)
            => ConfigureQueueAsync(channel, new QueueTopologyDefinition(
                RabbitMqConstants.PropostaAprovadaQueue,
                RabbitMqConstants.PropostaAprovadaRetryQueue,
                RabbitMqConstants.PropostaAprovadaDlq,
                RabbitMqConstants.PropostaAprovadaRoutingKey,
                RabbitMqConstants.PropostaAprovadaRetryRoutingKey,
                RabbitMqConstants.PropostaAprovadaDlqRoutingKey
            ), ct);

        private static Task ConfigurePropostaRejeitada(IChannel channel, CancellationToken ct)
            => ConfigureQueueAsync(channel, new QueueTopologyDefinition(
                RabbitMqConstants.PropostaRejeitadaQueue,
                RabbitMqConstants.PropostaRejeitadaRetryQueue,
                RabbitMqConstants.PropostaRejeitadaDlq,
                RabbitMqConstants.PropostaRejeitadaRoutingKey,
                RabbitMqConstants.PropostaRejeitadaRetryRoutingKey,
                RabbitMqConstants.PropostaRejeitadaDlqRoutingKey
            ), ct);

        private static Task ConfigureContratacaoEfetuada(IChannel channel, CancellationToken ct)
            => ConfigureQueueAsync(channel, new QueueTopologyDefinition(
                RabbitMqConstants.ContratacaoEfetuadaQueue,
                RabbitMqConstants.ContratacaoEfetuadaRetryQueue,
                RabbitMqConstants.ContratacaoEfetuadaDlq,
                RabbitMqConstants.ContratacaoEfetuadaRoutingKey,
                RabbitMqConstants.ContratacaoEfetuadaRetryRoutingKey,
                RabbitMqConstants.ContratacaoEfetuadaDlqRoutingKey
            ), ct);

        private static async Task ConfigureQueueAsync(IChannel channel, QueueTopologyDefinition q, CancellationToken ct)
        {
            // DLQ
            await channel.QueueDeclareAsync(
                queue: q.DeadLetterQueue,
                durable: true,
                exclusive: false,
                autoDelete: false,
                cancellationToken: ct);

            await channel.QueueBindAsync(
                queue: q.DeadLetterQueue,
                exchange: RabbitMqConstants.Exchange,
                routingKey: q.DlqRoutingKey,
                cancellationToken: ct);

            // Retry queue
            await channel.QueueDeclareAsync(
                queue: q.RetryQueue,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: new Dictionary<string, object?>
                {
                    ["x-message-ttl"] = 30000,
                    ["x-dead-letter-exchange"] = RabbitMqConstants.Exchange,
                    ["x-dead-letter-routing-key"] = q.RoutingKey
                },
                cancellationToken: ct);

            await channel.QueueBindAsync(
                queue: q.RetryQueue,
                exchange: RabbitMqConstants.Exchange,
                routingKey: q.RetryRoutingKey,
                cancellationToken: ct);

            // Main queue
            await channel.QueueDeclareAsync(
                queue: q.Queue,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: new Dictionary<string, object?>
                {
                    ["x-dead-letter-exchange"] = RabbitMqConstants.Exchange,
                    ["x-dead-letter-routing-key"] = q.RetryRoutingKey
                },
                cancellationToken: ct);

            await channel.QueueBindAsync(
                queue: q.Queue,
                exchange: RabbitMqConstants.Exchange,
                routingKey: q.RoutingKey,
                cancellationToken: ct);
        }

        private sealed record QueueTopologyDefinition(
            string Queue,
            string RetryQueue,
            string DeadLetterQueue,
            string RoutingKey,
            string RetryRoutingKey,
            string DlqRoutingKey);
    }
}
