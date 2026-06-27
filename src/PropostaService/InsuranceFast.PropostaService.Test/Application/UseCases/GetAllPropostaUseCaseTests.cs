using FluentAssertions;
using InsuranceFast.PropostaService.Application.UseCases;
using InsuranceFast.PropostaService.Domain.Entities;
using InsuranceFast.PropostaService.Domain.Repositories;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace InsuranceFast.PropostaService.Test.Application.UseCases
{
    public class GetAllPropostaUseCaseTests
    {
        private readonly IPropostaRepository _repository;
        private readonly ILogger<GetAllPropostaUseCase> _logger;

        private readonly GetAllPropostaUseCase _sut;

        public GetAllPropostaUseCaseTests()
        {
            _repository = Substitute.For<IPropostaRepository>();
            _logger = Substitute.For<ILogger<GetAllPropostaUseCase>>();

            _sut = new GetAllPropostaUseCase(_repository, _logger);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnMappedPropostas()
        {
            // Arrange
            var proposta1 =
                Proposta.Create(
                    "João",
                    100000,
                    true).Data!;

            var proposta2 =
                Proposta.Create(
                    "Maria",
                    50000,
                    false).Data!;

            var propostas = new List<Proposta>
            {
                proposta1,
                proposta2
            };

            _repository
                .GetAllAsync()
                .Returns(propostas);

            // Act
            var result =
                await _sut.ExecuteAsync();

            // Assert
            result.IsSuccess.Should().BeTrue();

            result.Data.Should().NotBeNull();

            result.Data.Should().HaveCount(2);

            result.Data!.First().Id
                .Should().Be(proposta1.Id);

            result.Data.First().NomeSegurado
                .Should().Be("João");

            result.Data.First().ValorSegurado
                .Should().Be(100000);

            result.Data.First().ContratacaoAutomatica
                .Should().BeTrue();

            result.Data.First().Status
                .Should().Be(proposta1.Status);

            await _repository
                .Received(1)
                .GetAllAsync();
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnEmptyCollection_WhenNoPropostasExist()
        {
            // Arrange
            _repository
                .GetAllAsync()
                .Returns(new List<Proposta>());

            // Act
            var result =
                await _sut.ExecuteAsync();

            // Assert
            result.IsSuccess.Should().BeTrue();

            result.Data.Should().NotBeNull();

            result.Data.Should().BeEmpty();

            await _repository
                .Received(1)
                .GetAllAsync();
        }
    }
}
