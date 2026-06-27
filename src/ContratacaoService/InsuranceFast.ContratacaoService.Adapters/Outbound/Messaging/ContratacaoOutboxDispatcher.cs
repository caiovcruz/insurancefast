using InsuranceFast.Contracts.Events;
using InsuranceFast.Messaging;
using InsuranceFast.Messaging.Interfaces;
using InsuranceFast.Outbox;
using System.Text.Json;

namespace InsuranceFast.ContratacaoService.Adapters.Outbound.Messaging
{
    public sealed class ContratacaoOutboxDispatcher : IOutboxDispatcher
    {
        private readonly IMessagePublisher _publisher;

        public ContratacaoOutboxDispatcher(IMessagePublisher publisher)
        {
            _publisher = publisher;
        }

        public async Task DispatchAsync(OutboxMessage message)
        {
            switch (message.Type)
            {
                case nameof(ContratacaoEfetuadaEvent):
                    var contratacaoEfetuada = JsonSerializer.Deserialize<ContratacaoEfetuadaEvent>(message.Payload);
                    await _publisher.PublishAsync(RabbitMqConstants.ContratacaoEfetuadaRoutingKey, contratacaoEfetuada!);
                    break;
            }
        }
    }
}
