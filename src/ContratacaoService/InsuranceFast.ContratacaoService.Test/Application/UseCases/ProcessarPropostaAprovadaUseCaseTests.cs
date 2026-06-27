using FluentAssertions;
using InsuranceFast.Contracts.Events;
using InsuranceFast.ContratacaoService.Application.Ports.In;
using InsuranceFast.ContratacaoService.Application.Requests;
using InsuranceFast.ContratacaoService.Application.UseCases;
using InsuranceFast.Shared.Wrapper;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace InsuranceFast.ContratacaoService.Test.Application.UseCases
{
    public class ProcessarPropostaAprovadaUseCaseTests
    {
        private readonly IEfetuarContratacaoUseCase _efetuarContratacao;
        private readonly ILogger<ProcessarPropostaAprovadaUseCase> _logger;
        private readonly ProcessarPropostaAprovadaUseCase _sut;

        public ProcessarPropostaAprovadaUseCaseTests()
        {
            _efetuarContratacao = Substitute.For<IEfetuarContratacaoUseCase>();
            _logger = Substitute.For<ILogger<ProcessarPropostaAprovadaUseCase>>();

            _sut = new ProcessarPropostaAprovadaUseCase(_efetuarContratacao, _logger);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldCallContratacao_WhenContratacaoAutomaticaIsTrue()
        {
            // Arrange
            var message = new PropostaAprovadaEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                true);

            _efetuarContratacao
                .ExecuteAsync(Arg.Any<EfetuarContratacaoCommand>())
                .Returns(Result<Guid>.Success(Guid.NewGuid()));

            // Act
            var result = await _sut.ExecuteAsync(message);

            // Assert
            result.IsSuccess.Should().BeTrue();

            await _efetuarContratacao
                .Received(1)
                .ExecuteAsync(Arg.Is<EfetuarContratacaoCommand>(cmd =>
                    cmd.PropostaId == message.PropostaId &&
                    cmd.Origem == EfetuarContratacaoCommand.OrigemContratacao.Automatica));
        }

        [Fact]
        public async Task ExecuteAsync_ShouldNotCallContratacao_WhenContratacaoAutomaticaIsFalse()
        {
            // Arrange
            var message = new PropostaAprovadaEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                false);

            // Act
            var result = await _sut.ExecuteAsync(message);

            // Assert
            result.IsSuccess.Should().BeTrue();

            await _efetuarContratacao
                .DidNotReceive()
                .ExecuteAsync(Arg.Any<EfetuarContratacaoCommand>());
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnSuccess_RegardlessOfContratacaoResult()
        {
            // Arrange
            var message = new PropostaAprovadaEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                true);

            _efetuarContratacao
                .ExecuteAsync(Arg.Any<EfetuarContratacaoCommand>())
                .Returns(Result<Guid>.Failure(ResultStatus.Error, new Shared.Domain.Error(Code: "", Message: "Fail")));

            // Act
            var result = await _sut.ExecuteAsync(message);

            // Assert
            result.IsSuccess.Should().BeTrue();
        }

        [Fact]
        public async Task ExecuteAsync_ShouldSendCorrectCommand()
        {
            // Arrange
            var message = new PropostaAprovadaEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                true);

            _efetuarContratacao
                .ExecuteAsync(Arg.Any<EfetuarContratacaoCommand>())
                .Returns(Result<Guid>.Success(Guid.NewGuid()));

            // Act
            await _sut.ExecuteAsync(message);

            // Assert
            await _efetuarContratacao
                .Received(1)
                .ExecuteAsync(Arg.Is<EfetuarContratacaoCommand>(cmd =>
                    cmd.PropostaId == message.PropostaId &&
                    cmd.Origem == EfetuarContratacaoCommand.OrigemContratacao.Automatica));
        }
    }
}
