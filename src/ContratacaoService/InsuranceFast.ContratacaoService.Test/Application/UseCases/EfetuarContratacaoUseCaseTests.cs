using Castle.Core.Logging;
using FluentAssertions;
using InsuranceFast.Contracts.Events;
using InsuranceFast.ContratacaoService.Application.DTOs;
using InsuranceFast.ContratacaoService.Application.Ports.Out;
using InsuranceFast.ContratacaoService.Application.Requests;
using InsuranceFast.ContratacaoService.Application.UseCases;
using InsuranceFast.ContratacaoService.Domain.Entities;
using InsuranceFast.ContratacaoService.Domain.Errors;
using InsuranceFast.ContratacaoService.Domain.Repositories;
using InsuranceFast.Outbox;
using InsuranceFast.Shared.Domain.Enum;
using InsuranceFast.Shared.Repository.Interfaces;
using InsuranceFast.Shared.Wrapper;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace InsuranceFast.ContratacaoService.Test.Application.UseCases
{
    public class EfetuarContratacaoUseCaseTests
    {
        private readonly IContratacaoRepository _repository;
        private readonly IIntegrationEventService _integrationEventService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPropostaGateway _propostaGateway;
        private readonly ILogger<EfetuarContratacaoUseCase> _logger;

        private readonly EfetuarContratacaoUseCase _sut;

        public EfetuarContratacaoUseCaseTests()
        {
            _repository = Substitute.For<IContratacaoRepository>();
            _integrationEventService = Substitute.For<IIntegrationEventService>();
            _unitOfWork = Substitute.For<IUnitOfWork>();
            _propostaGateway = Substitute.For<IPropostaGateway>();
            _logger = Substitute.For<ILogger<EfetuarContratacaoUseCase>>();

            _sut = new EfetuarContratacaoUseCase(_repository, _integrationEventService, _unitOfWork, _propostaGateway, _logger);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnSuccess_WhenContratacaoExists_AndOrigemAutomatica()
        {
            // Arrange
            var propostaId = Guid.NewGuid();

            var existing = Contratacao.Create(propostaId).Data!;

            _repository
                .GetByPropostaIdAsync(propostaId)
                .Returns(existing);

            var request = new EfetuarContratacaoCommand
            {
                PropostaId = propostaId,
                Origem = EfetuarContratacaoCommand.OrigemContratacao.Automatica
            };

            // Act
            var result = await _sut.ExecuteAsync(request);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Status.Should().Be(ResultStatus.Created);
            result.Data.Should().Be(existing.Id);

            await _integrationEventService
                .DidNotReceive()
                .AddAsync(Arg.Any<ContratacaoEfetuadaEvent>());

            await _unitOfWork
                .DidNotReceive()
                .SaveChangesAsync();
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnConflict_WhenContratacaoExists_AndOrigemManual()
        {
            // Arrange
            var propostaId = Guid.NewGuid();

            var existing = Contratacao.Create(propostaId).Data!;

            _repository
                .GetByPropostaIdAsync(propostaId)
                .Returns(existing);

            var request = new EfetuarContratacaoCommand
            {
                PropostaId = propostaId,
                Origem = EfetuarContratacaoCommand.OrigemContratacao.Manual
            };

            // Act
            var result = await _sut.ExecuteAsync(request);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Status.Should().Be(ResultStatus.Conflict);

            result.Errors.Should()
                .Contain(ContratacaoErrors.ContratacaoExistente);

            await _integrationEventService
                .DidNotReceive()
                .AddAsync(Arg.Any<ContratacaoEfetuadaEvent>());

            await _unitOfWork
                .DidNotReceive()
                .SaveChangesAsync();
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnFailure_WhenPropostaGatewayFails()
        {
            // Arrange
            var propostaId = Guid.NewGuid();

            _repository
                .GetByPropostaIdAsync(propostaId)
                .Returns((Contratacao?)null);

            _propostaGateway
                .GetPropostaByIdAsync(propostaId)
                .Returns(Result<PropostaDto>.Failure(
                    ResultStatus.NotFound, new Shared.Domain.Error(Code: "", Message: "Not found")));

            var request = new EfetuarContratacaoCommand
            {
                PropostaId = propostaId,
                Origem = EfetuarContratacaoCommand.OrigemContratacao.Manual
            };

            // Act
            var result = await _sut.ExecuteAsync(request);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Status.Should().Be(ResultStatus.NotFound);

            await _integrationEventService
                .DidNotReceive()
                .AddAsync(Arg.Any<ContratacaoEfetuadaEvent>());

            await _repository
                .DidNotReceive()
                .AddAsync(Arg.Any<Contratacao>());
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnConflict_WhenPropostaIsNotApproved()
        {
            // Arrange
            var propostaId = Guid.NewGuid();

            _repository
                .GetByPropostaIdAsync(propostaId)
                .Returns((Contratacao?)null);

            _propostaGateway
                .GetPropostaByIdAsync(propostaId)
                .Returns(Result<PropostaDto>.Success(
                    new PropostaDto
                    {
                        Id = propostaId,
                        Status = StatusProposta.EmAnalise
                    }));

            var request = new EfetuarContratacaoCommand
            {
                PropostaId = propostaId,
                Origem = EfetuarContratacaoCommand.OrigemContratacao.Manual
            };

            // Act
            var result = await _sut.ExecuteAsync(request);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Status.Should().Be(ResultStatus.Conflict);

            result.Errors.Should()
                .Contain(ContratacaoErrors.PropostaNaoAprovada);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldCreateContratacaoSuccessfully()
        {
            // Arrange
            var propostaId = Guid.NewGuid();

            _repository
                .GetByPropostaIdAsync(propostaId)
                .Returns((Contratacao?)null);

            _propostaGateway
                .GetPropostaByIdAsync(propostaId)
                .Returns(Result<PropostaDto>.Success(
                    new PropostaDto
                    {
                        Id = propostaId,
                        Status = StatusProposta.Aprovada
                    }));

            _repository
                .AddAsync(Arg.Any<Contratacao>())
                .Returns(Task.CompletedTask);

            var request = new EfetuarContratacaoCommand
            {
                PropostaId = propostaId,
                Origem = EfetuarContratacaoCommand.OrigemContratacao.Manual
            };

            // Act
            var result = await _sut.ExecuteAsync(request);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Status.Should().Be(ResultStatus.Created);

            await _repository
                .Received(1)
                .AddAsync(Arg.Any<Contratacao>());

            await _integrationEventService
                .Received(1)
                .AddAsync(Arg.Any<ContratacaoEfetuadaEvent>());

            await _unitOfWork
                .Received(1)
                .SaveChangesAsync();
        }

        [Fact]
        public async Task ExecuteAsync_ShouldNotSave_WhenContratacaoCreationFails()
        {
            // Arrange
            var propostaId = Guid.NewGuid();

            _repository
                .GetByPropostaIdAsync(propostaId)
                .Returns((Contratacao?)null);

            _propostaGateway
                .GetPropostaByIdAsync(propostaId)
                .Returns(Result<PropostaDto>.Success(
                    new PropostaDto
                    {
                        Id = propostaId,
                        Status = StatusProposta.EmAnalise
                    }));

            var request = new EfetuarContratacaoCommand
            {
                PropostaId = propostaId,
                Origem = EfetuarContratacaoCommand.OrigemContratacao.Manual
            };

            // Simula falha de domínio
            Contratacao.Create(propostaId);

            // Act
            var result = await _sut.ExecuteAsync(request);

            // Assert
            await _integrationEventService
                .DidNotReceive()
                .AddAsync(Arg.Any<ContratacaoEfetuadaEvent>());

            await _unitOfWork
                .DidNotReceive()
                .SaveChangesAsync();
        }


    }
}
