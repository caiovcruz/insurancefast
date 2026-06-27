using FluentAssertions;
using InsuranceFast.Contracts.Events;
using InsuranceFast.Messaging;
using InsuranceFast.Messaging.Interfaces;
using InsuranceFast.Outbox;
using InsuranceFast.PropostaService.Adapters.Outbound.Messaging;
using NSubstitute;
using System.Text.Json;

namespace InsuranceFast.PropostaService.Test.Adapters.Messaging
{
    public class PropostaOutboxDispatcherTests
    {
        private readonly IMessagePublisher _publisher;
        private readonly PropostaOutboxDispatcher _sut;

        public PropostaOutboxDispatcherTests()
        {
            _publisher = Substitute.For<IMessagePublisher>();
            _sut = new PropostaOutboxDispatcher(_publisher);
        }

        [Fact]
        public async Task DispatchAsync_ShouldPublishPropostaAprovadaEvent()
        {
            // Arrange
            var evt = new PropostaAprovadaEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                true);

            var message = new OutboxMessage(
                nameof(PropostaAprovadaEvent),
                JsonSerializer.Serialize(evt));

            // Act
            await _sut.DispatchAsync(message);

            // Assert
            await _publisher
                .Received(1)
                .PublishAsync(
                    RabbitMqConstants.PropostaAprovadaRoutingKey,
                    Arg.Is<PropostaAprovadaEvent>(x =>
                        x.PropostaId == evt.PropostaId &&
                        x.ContratacaoAutomatica == evt.ContratacaoAutomatica));
        }

        [Fact]
        public async Task DispatchAsync_ShouldPublishPropostaRejeitadaEvent()
        {
            // Arrange
            var evt = new PropostaRejeitadaEvent(
                Guid.NewGuid(),
                DateTime.UtcNow);

            var message = new OutboxMessage(
                nameof(PropostaRejeitadaEvent),
                JsonSerializer.Serialize(evt));

            // Act
            await _sut.DispatchAsync(message);

            // Assert
            await _publisher
                .Received(1)
                .PublishAsync(
                    RabbitMqConstants.PropostaRejeitadaRoutingKey,
                    Arg.Is<PropostaRejeitadaEvent>(x =>
                        x.PropostaId == evt.PropostaId));
        }

        [Fact]
        public async Task DispatchAsync_ShouldDoNothing_WhenTypeIsUnknown()
        {
            // Arrange
            var message = new OutboxMessage(
                "TipoDesconhecido",
                "{}");

            // Act
            await _sut.DispatchAsync(message);

            // Assert
            await _publisher
                .DidNotReceive()
                .PublishAsync(
                    Arg.Any<string>(),
                    Arg.Any<object>());
        }

        [Fact]
        public async Task DispatchAsync_ShouldThrow_WhenPayloadIsInvalid()
        {
            // Arrange
            var message = new OutboxMessage(
                nameof(PropostaAprovadaEvent),
                "payload-invalido");

            // Act
            var act = () => _sut.DispatchAsync(message);

            // Assert
            await act.Should().ThrowAsync<JsonException>();
        }
    }
}
