using InsuranceFast.Contracts.Events;
using InsuranceFast.ContratacaoService.Application.Ports.In;
using InsuranceFast.Messaging;
using InsuranceFast.Messaging.Interfaces;
using InsuranceFast.Shared.Domain;
using InsuranceFast.Shared.Wrapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace InsuranceFast.ContratacaoService.Adapters.Inbound.Messaging.Consumers
{
    public sealed class ContratacaoEfetuadaConsumer : RabbitMqConsumer
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public ContratacaoEfetuadaConsumer(
            IRabbitMqConnection connection,
            IServiceScopeFactory scopeFactory,
            ILogger<ContratacaoEfetuadaConsumer> logger)
            : base(connection, logger)
        {
            _scopeFactory = scopeFactory;
        }

        protected override string QueueName => RabbitMqConstants.ContratacaoEfetuadaQueue;
        protected override string RetryQueueName => RabbitMqConstants.ContratacaoEfetuadaRetryQueue;
        protected override string DeadLetterRoutingKey => RabbitMqConstants.ContratacaoEfetuadaDlqRoutingKey;

        protected override async Task<Result> HandleAsync(string message, CancellationToken cancellationToken)
        {
            var evento = JsonSerializer.Deserialize<ContratacaoEfetuadaEvent>(message);

            if (evento == null)
                return Result.Failure(ResultStatus.Error, new Error(Code: "ContratacaoEfetuadaConsumer.MensagemInvalida", Message: "Mensagem inválida."));

            using var scope = _scopeFactory.CreateScope();
            var useCase = scope.ServiceProvider.GetRequiredService<IProcessarContratacaoEfetuadaUseCase>();

            return await useCase.ExecuteAsync(evento);
        }
    }
}
