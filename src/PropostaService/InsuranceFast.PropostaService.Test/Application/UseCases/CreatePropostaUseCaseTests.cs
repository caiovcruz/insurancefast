using FluentAssertions;
using InsuranceFast.PropostaService.Application.Requests;
using InsuranceFast.PropostaService.Application.UseCases;
using InsuranceFast.PropostaService.Domain.Entities;
using InsuranceFast.PropostaService.Domain.Repositories;
using InsuranceFast.Shared.Repository.Interfaces;
using InsuranceFast.Shared.Wrapper;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace InsuranceFast.PropostaService.Test.Application.UseCases
{
    public class CreatePropostaUseCaseTests
    {
        private readonly IPropostaRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreatePropostaUseCase> _logger;

        private readonly CreatePropostaUseCase _sut;

        public CreatePropostaUseCaseTests()
        {
            _repository = Substitute.For<IPropostaRepository>();
            _unitOfWork = Substitute.For<IUnitOfWork>();
            _logger = Substitute.For<ILogger<CreatePropostaUseCase>>();

            _sut = new CreatePropostaUseCase(_repository, _unitOfWork, _logger);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldCreateProposta_WhenRequestIsValid()
        {
            // Arrange
            var request = new CreatePropostaRequest
            {
                NomeSegurado = "João Silva",
                ValorSegurado = 100000,
                ContratacaoAutomatica = true
            };

            // Act
            var result = await _sut.ExecuteAsync(request);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Status.Should().Be(ResultStatus.Created);
            result.Data.Should().NotBe(Guid.Empty);

            await _repository
                .Received(1)
                .AddAsync(Arg.Any<Proposta>());

            await _unitOfWork
                .Received(1)
                .SaveChangesAsync();
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public async Task ExecuteAsync_ShouldReturnFailure_WhenNomeSeguradoIsInvalid(
            string nomeSegurado)
        {
            // Arrange
            var request = new CreatePropostaRequest
            {
                NomeSegurado = nomeSegurado,
                ValorSegurado = 100000,
                ContratacaoAutomatica = true
            };

            // Act
            var result = await _sut.ExecuteAsync(request);

            // Assert
            result.IsSuccess.Should().BeFalse();

            await _repository
                .DidNotReceive()
                .AddAsync(Arg.Any<Proposta>());

            await _unitOfWork
                .DidNotReceive()
                .SaveChangesAsync();
        }

        [Fact]
        public async Task ExecuteAsync_ShouldThrowException_WhenRepositoryThrows()
        {
            // Arrange
            var request = new CreatePropostaRequest
            {
                NomeSegurado = "João Silva",
                ValorSegurado = 100000,
                ContratacaoAutomatica = true
            };

            _repository
                .When(x => x.AddAsync(Arg.Any<Proposta>()))
                .Do(_ => throw new Exception());

            // Act
            var act = () => _sut.ExecuteAsync(request);

            // Assert
            await act.Should().ThrowAsync<Exception>();

            await _repository
                .Received(1)
                .AddAsync(Arg.Any<Proposta>());

            await _unitOfWork
                .DidNotReceive()
                .SaveChangesAsync();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task ExecuteAsync_ShouldReturnFailure_WhenValorSeguradoIsInvalid(decimal valor)
        {
            var request = new CreatePropostaRequest
            {
                NomeSegurado = "João Silva",
                ValorSegurado = valor,
                ContratacaoAutomatica = false
            };

            var result = await _sut.ExecuteAsync(request);

            result.IsSuccess.Should().BeFalse();

            await _repository
                .DidNotReceive()
                .AddAsync(Arg.Any<Proposta>());

            await _unitOfWork
                .DidNotReceive()
                .SaveChangesAsync();
        }
    }
}
