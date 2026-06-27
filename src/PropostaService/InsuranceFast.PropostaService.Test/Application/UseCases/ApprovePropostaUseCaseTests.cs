using FluentAssertions;
using InsuranceFast.Contracts.Events;
using InsuranceFast.Outbox;
using InsuranceFast.PropostaService.Application.UseCases;
using InsuranceFast.PropostaService.Domain.Entities;
using InsuranceFast.PropostaService.Domain.Errors;
using InsuranceFast.PropostaService.Domain.Repositories;
using InsuranceFast.Shared.Domain.Enum;
using InsuranceFast.Shared.Repository.Interfaces;
using InsuranceFast.Shared.Wrapper;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace InsuranceFast.PropostaService.Test.Application.UseCases
{
    public class ApprovePropostaUseCaseTests
    {
        private readonly IPropostaRepository _repository;
        private readonly IIntegrationEventService _integrationEventService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ApprovePropostaUseCase> _logger;

        private readonly ApprovePropostaUseCase _sut;

        public ApprovePropostaUseCaseTests()
        {
            _repository = Substitute.For<IPropostaRepository>();
            _integrationEventService = Substitute.For<IIntegrationEventService>();
            _unitOfWork = Substitute.For<IUnitOfWork>();
            _logger = Substitute.For<ILogger<ApprovePropostaUseCase>>();

            _sut = new ApprovePropostaUseCase(_repository, _integrationEventService, _unitOfWork, _logger);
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
            var result = await _sut.ExecuteAsync(propostaId);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Status.Should().Be(ResultStatus.NotFound);
            result.Errors.Should().Contain(PropostaErrors.NaoEncontrada);

            _repository
                .DidNotReceive()
                .Update(Arg.Any<Proposta>());

            await _integrationEventService
                .DidNotReceive()
                .AddAsync(Arg.Any<PropostaAprovadaEvent>());

            await _unitOfWork
                .DidNotReceive()
                .SaveChangesAsync();
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnFailure_WhenPropostaCannotBeApproved()
        {
            // Arrange
            var proposta =
                Proposta
                    .Create(
                        "João",
                        100000,
                        false)
                    .Data!;

            proposta.Rejeitar();

            _repository
                .GetByIdAsync(proposta.Id)
                .Returns(proposta);

            // Act
            var result =
                await _sut.ExecuteAsync(proposta.Id);

            // Assert
            result.IsSuccess.Should().BeFalse();

            _repository
                .DidNotReceive()
                .Update(Arg.Any<Proposta>());

            await _integrationEventService
                .DidNotReceive()
                .AddAsync(Arg.Any<PropostaAprovadaEvent>());

            await _unitOfWork
                .DidNotReceive()
                .SaveChangesAsync();
        }

        [Fact]
        public async Task ExecuteAsync_ShouldApproveProposta()
        {
            // Arrange
            var proposta =
                Proposta
                    .Create(
                        "João",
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

            proposta.Status.Should()
                .Be(StatusProposta.Aprovada);

            _repository
                .Received(1)
                .Update(proposta);

            await _unitOfWork
                .Received(1)
                .SaveChangesAsync();
        }

        [Fact]
        public async Task ExecuteAsync_ShouldAddIntegrationEvent()
        {
            // Arrange
            var proposta =
                Proposta
                    .Create(
                        "João",
                        100000,
                        true)
                    .Data!;

            _repository
                .GetByIdAsync(proposta.Id)
                .Returns(proposta);

            // Act
            await _sut.ExecuteAsync(proposta.Id);

            // Assert
            await _integrationEventService
                .Received(1)
                .AddAsync(
                    Arg.Is<PropostaAprovadaEvent>(e =>
                        e.PropostaId == proposta.Id &&
                        e.ContratacaoAutomatica ==
                            proposta.ContratacaoAutomatica));
        }

        [Fact]
        public async Task ExecuteAsync_ShouldUpdateAndAddEventBeforeCommit()
        {
            // Arrange
            var proposta =
                Proposta
                    .Create(
                        "João",
                        100000,
                        true)
                    .Data!;

            _repository
                .GetByIdAsync(proposta.Id)
                .Returns(proposta);

            // Act
            await _sut.ExecuteAsync(proposta.Id);

            // Assert
            Received.InOrder(() =>
            {
                _repository.Update(proposta);
                _integrationEventService.AddAsync(Arg.Any<PropostaAprovadaEvent>());
                _unitOfWork.SaveChangesAsync();
            });
        }

        [Fact]
        public async Task ExecuteAsync_ShouldThrow_WhenIntegrationEventServiceThrows()
        {
            // Arrange
            var proposta =
                Proposta
                    .Create(
                        "João",
                        100000,
                        true)
                    .Data!;

            _repository
                .GetByIdAsync(proposta.Id)
                .Returns(proposta);

            _integrationEventService
                .When(x => x.AddAsync(Arg.Any<PropostaAprovadaEvent>()))
                .Do(_ => throw new Exception("Erro no Outbox"));

            // Act
            var act =
                () => _sut.ExecuteAsync(proposta.Id);

            // Assert
            await act
                .Should()
                .ThrowAsync<Exception>()
                .WithMessage("Erro no Outbox");

            await _unitOfWork
                .DidNotReceive()
                .SaveChangesAsync();
        }

        [Fact]
        public async Task ExecuteAsync_ShouldNotCommit_WhenEventFails()
        {
            // Arrange
            var proposta =
                Proposta
                    .Create(
                        "João",
                        100000,
                        true)
                    .Data!;

            _repository
                .GetByIdAsync(proposta.Id)
                .Returns(proposta);

            _integrationEventService
                .When(x => x.AddAsync(Arg.Any<PropostaAprovadaEvent>()))
                .Do(_ => throw new Exception());

            // Act
            var act =
                () => _sut.ExecuteAsync(proposta.Id);

            // Assert
            await act.Should().ThrowAsync<Exception>();

            await _unitOfWork
                .DidNotReceive()
                .SaveChangesAsync();
        }
    }
}
