using FluentAssertions;
using InsuranceFast.PropostaService.Application.UseCases;
using InsuranceFast.PropostaService.Domain.Entities;
using InsuranceFast.PropostaService.Domain.Errors;
using InsuranceFast.PropostaService.Domain.Repositories;
using InsuranceFast.Shared.Wrapper;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace InsuranceFast.PropostaService.Test.Application.UseCases
{
    public class GetPropostaUseCaseTests
    {
        private readonly IPropostaRepository _repository;
        private readonly ILogger<GetPropostaUseCase> _logger;

        private readonly GetPropostaUseCase _sut;

        public GetPropostaUseCaseTests()
        {
            _repository = Substitute.For<IPropostaRepository>();
            _logger = Substitute.For<ILogger<GetPropostaUseCase>>();

            _sut = new GetPropostaUseCase(_repository, _logger);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnProposta_WhenPropostaExists()
        {
            // Arrange
            var proposta =
                Proposta
                    .Create(
                        "João Silva",
                        100000,
                        true)
                    .Data!;

            _repository
                .GetByIdAsync(proposta.Id)
                .Returns(proposta);

            // Act
            var result =
                await _sut.ExecuteAsync(proposta.Id);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Status.Should().Be(ResultStatus.Ok);

            result.Data.Should().NotBeNull();

            result.Data!.Id.Should().Be(proposta.Id);
            result.Data.NomeSegurado.Should().Be(proposta.NomeSegurado);
            result.Data.ValorSegurado.Should().Be(proposta.ValorSegurado);
            result.Data.ContratacaoAutomatica.Should().Be(proposta.ContratacaoAutomatica);
            result.Data.Status.Should().Be(proposta.Status);
            result.Data.DataCriacao.Should().Be(proposta.DataCriacao);

            await _repository
                .Received(1)
                .GetByIdAsync(proposta.Id);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnNotFound_WhenPropostaDoesNotExist()
        {
            // Arrange
            var propostaId = Guid.NewGuid();

            _repository
                .GetByIdAsync(propostaId)
                .Returns((Proposta?)null);

            // Act
            var result =
                await _sut.ExecuteAsync(propostaId);

            // Assert
            result.IsSuccess.Should().BeFalse();

            result.Status.Should().Be(ResultStatus.NotFound);

            result.Errors.Should().Contain(PropostaErrors.NaoEncontrada);

            await _repository
                .Received(1)
                .GetByIdAsync(propostaId);
        }
    }
}
