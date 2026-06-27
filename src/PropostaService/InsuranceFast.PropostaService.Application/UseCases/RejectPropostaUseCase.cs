using InsuranceFast.Contracts.Events;
using InsuranceFast.Outbox;
using InsuranceFast.PropostaService.Application.Ports.In;
using InsuranceFast.PropostaService.Domain.Errors;
using InsuranceFast.PropostaService.Domain.Repositories;
using InsuranceFast.Shared.Domain;
using InsuranceFast.Shared.Repository.Interfaces;
using InsuranceFast.Shared.Wrapper;
using Microsoft.Extensions.Logging;

namespace InsuranceFast.PropostaService.Application.UseCases
{
    public sealed class RejectPropostaUseCase : IRejectPropostaUseCase
    {
        private readonly IPropostaRepository _repository;
        private readonly IIntegrationEventService _integrationEventService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RejectPropostaUseCase> _logger;


        public RejectPropostaUseCase(
            IPropostaRepository repository,
            IIntegrationEventService integrationEventService,
            IUnitOfWork unitOfWork,
            ILogger<RejectPropostaUseCase> logger)
        {
            _repository = repository;
            _integrationEventService = integrationEventService;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<Result> ExecuteAsync(Guid propostaId)
        {
            var proposta = await _repository.GetByIdAsync(propostaId);

            if (proposta == null)
                return Result.Failure(ResultStatus.NotFound, PropostaErrors.NaoEncontrada);

            var rejeitarResult = proposta.Rejeitar();

            if (!rejeitarResult.IsSuccess)
                return rejeitarResult;

            _repository.Update(proposta);
            await _integrationEventService.AddAsync(new PropostaRejeitadaEvent(proposta.Id, DateTime.UtcNow));
            await _unitOfWork.SaveChangesAsync();

            return Result.Success();
        }
    }
}
