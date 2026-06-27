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
    public sealed class PropostaRejeitadaConsumer : RabbitMqConsumer
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public PropostaRejeitadaConsumer(
            IRabbitMqConnection connection,
            IServiceScopeFactory scopeFactory,
            ILogger<PropostaRejeitadaConsumer> logger)
            : base(connection, logger)
        {
            _scopeFactory = scopeFactory;
        }

        protected override string QueueName => RabbitMqConstants.PropostaRejeitadaQueue;
        protected override string RetryQueueName => RabbitMqConstants.PropostaRejeitadaRetryQueue;
        protected override string DeadLetterRoutingKey => RabbitMqConstants.PropostaRejeitadaDlqRoutingKey;

        protected override async Task<Result> HandleAsync(string message, CancellationToken cancellationToken)
        {
            var evento = JsonSerializer.Deserialize<PropostaRejeitadaEvent>(message);

            if (evento == null)
                return Result.Failure(ResultStatus.Error, new Error(Code: "PropostaRejeitadaConsumer.MensagemInvalida", Message: "Mensagem inválida."));

            using var scope = _scopeFactory.CreateScope();
            var useCase = scope.ServiceProvider.GetRequiredService<IProcessarPropostaRejeitadaUseCase>();

            return await useCase.ExecuteAsync(evento);
        }
    }
}
