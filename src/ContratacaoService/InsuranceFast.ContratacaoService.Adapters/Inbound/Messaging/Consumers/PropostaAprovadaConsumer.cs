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
    public sealed class PropostaAprovadaConsumer : RabbitMqConsumer
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public PropostaAprovadaConsumer(
            IRabbitMqConnection connection,
            IServiceScopeFactory scopeFactory,
            ILogger<PropostaAprovadaConsumer> logger)
            : base(connection, logger)
        {
            _scopeFactory = scopeFactory;
        }

        protected override string QueueName => RabbitMqConstants.PropostaAprovadaQueue;
        protected override string RetryQueueName => RabbitMqConstants.PropostaAprovadaRetryQueue;
        protected override string DeadLetterRoutingKey => RabbitMqConstants.PropostaAprovadaDlqRoutingKey;

        protected override async Task<Result> HandleAsync(string message, CancellationToken cancellationToken)
        {
            var evento = JsonSerializer.Deserialize<PropostaAprovadaEvent>(message);

            if (evento == null)
                return Result.Failure(ResultStatus.Error, new Error(Code: "PropostaAprovadaConsumer.MensagemInvalida", Message: "Mensagem inválida."));

            using var scope = _scopeFactory.CreateScope();
            var useCase = scope.ServiceProvider.GetRequiredService<IProcessarPropostaAprovadaUseCase>();

            return await useCase.ExecuteAsync(evento);
        }
    }
}
