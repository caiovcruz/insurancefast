using FluentAssertions;
using InsuranceFast.Contracts.Events;
using InsuranceFast.ContratacaoService.Application.Ports.In;
using InsuranceFast.Messaging.Interfaces;
using InsuranceFast.Shared.Wrapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NSubstitute;
using System.Reflection;
using System.Text.Json;
using InsuranceFast.ContratacaoService.Adapters.Inbound.Messaging.Consumers;

namespace InsuranceFast.ContratacaoService.Test.Adapters.Messaging
{
    public class PropostaAprovadaConsumerTests
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IServiceScope _scope;
        private readonly IServiceProvider _provider;
        private readonly IProcessarPropostaAprovadaUseCase _useCase;
        private readonly ILogger<PropostaAprovadaConsumer> _logger;

        private readonly PropostaAprovadaConsumer _sut;

        public PropostaAprovadaConsumerTests()
        {
            _scopeFactory = Substitute.For<IServiceScopeFactory>();
            _scope = Substitute.For<IServiceScope>();
            _provider = Substitute.For<IServiceProvider>();
            _useCase = Substitute.For<IProcessarPropostaAprovadaUseCase>();
            _logger = Substitute.For<ILogger<PropostaAprovadaConsumer>>();

            _scopeFactory.CreateScope().Returns(_scope);
            _scope.ServiceProvider.Returns(_provider);

            _provider
                .GetService(typeof(IProcessarPropostaAprovadaUseCase))
                .Returns(_useCase);

            _sut = new PropostaAprovadaConsumer(
                Substitute.For<IRabbitMqConnection>(),
                _scopeFactory,
                _logger);
        }

        [Fact]
        public async Task HandleAsync_ShouldCallUseCase_WhenMessageIsValid()
        {
            // Arrange
            var evento = new PropostaAprovadaEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                true);

            var message = JsonSerializer.Serialize(evento);

            _useCase
                .ExecuteAsync(evento)
                .Returns(Result.Success());

            // Act
            var result = await InvokeHandle(message);

            // Assert
            result.IsSuccess.Should().BeTrue();

            await _useCase
                .Received(1)
                .ExecuteAsync(Arg.Is<PropostaAprovadaEvent>(x =>
                    x.PropostaId == evento.PropostaId &&
                    x.ContratacaoAutomatica == evento.ContratacaoAutomatica));
        }

        [Fact]
        public async Task HandleAsync_ShouldResolveUseCase_FromScope()
        {
            // Arrange
            var evento = new PropostaAprovadaEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                true);

            var message = JsonSerializer.Serialize(evento);

            // Act
            await InvokeHandle(message);

            // Assert
            _provider
                .Received(1)
                .GetService(typeof(IProcessarPropostaAprovadaUseCase));
        }

        private async Task<Result> InvokeHandle(string message)
        {
            var method = typeof(PropostaAprovadaConsumer)
                .GetMethod("HandleAsync", BindingFlags.Instance | BindingFlags.NonPublic);

            return await (Task<Result>)method!
                .Invoke(_sut, new object[] { message, CancellationToken.None })!;
        }
    }
}
