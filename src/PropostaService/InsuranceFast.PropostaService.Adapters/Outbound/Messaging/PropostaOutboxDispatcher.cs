using InsuranceFast.Contracts.Events;
using InsuranceFast.Messaging;
using InsuranceFast.Messaging.Interfaces;
using InsuranceFast.Outbox;
using System.Text.Json;

namespace InsuranceFast.PropostaService.Adapters.Outbound.Messaging
{
    public sealed class PropostaOutboxDispatcher : IOutboxDispatcher
    {
        private readonly IMessagePublisher _publisher;

        public PropostaOutboxDispatcher(IMessagePublisher publisher)
        {
            _publisher = publisher;
        }

        public async Task DispatchAsync(OutboxMessage message)
        {
            switch (message.Type)
            {
                case nameof(PropostaAprovadaEvent):
                    var propostaAprovada = JsonSerializer.Deserialize<PropostaAprovadaEvent>(message.Payload);
                    await _publisher.PublishAsync(RabbitMqConstants.PropostaAprovadaRoutingKey, propostaAprovada!);
                    break;

                case nameof(PropostaRejeitadaEvent):
                    var propostaRejeitada = JsonSerializer.Deserialize<PropostaRejeitadaEvent>(message.Payload);
                    await _publisher.PublishAsync(RabbitMqConstants.PropostaRejeitadaRoutingKey, propostaRejeitada!);
                    break;
            }
        }
    }
}
