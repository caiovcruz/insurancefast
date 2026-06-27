using InsuranceFast.Contracts.Events;
using InsuranceFast.ContratacaoService.Application.Ports.In;
using InsuranceFast.ContratacaoService.Application.Ports.Out;
using InsuranceFast.ContratacaoService.Application.Requests;
using InsuranceFast.ContratacaoService.Domain.Entities;
using InsuranceFast.ContratacaoService.Domain.Errors;
using InsuranceFast.ContratacaoService.Domain.Repositories;
using InsuranceFast.Outbox;
using InsuranceFast.Shared.Domain.Enum;
using InsuranceFast.Shared.Repository.Interfaces;
using InsuranceFast.Shared.Wrapper;
using Microsoft.Extensions.Logging;

namespace InsuranceFast.ContratacaoService.Application.UseCases
{
    public class EfetuarContratacaoUseCase : IEfetuarContratacaoUseCase
    {
        private readonly IContratacaoRepository _repository;
        private readonly IIntegrationEventService _integrationEventService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPropostaGateway _propostaGateway;
        private readonly ILogger<EfetuarContratacaoUseCase> _logger;

        public EfetuarContratacaoUseCase(
            IContratacaoRepository repository,
            IIntegrationEventService integrationEventService,
            IUnitOfWork unitOfWork,
            IPropostaGateway propostaGateway,
            ILogger<EfetuarContratacaoUseCase> logger)
        {
            _repository = repository;
            _integrationEventService = integrationEventService; 
            _unitOfWork = unitOfWork;
            _propostaGateway = propostaGateway;
            _logger = logger;
        }

        public async Task<Result<Guid>> ExecuteAsync(EfetuarContratacaoCommand request)
        {
            var contratacao = await _repository.GetByPropostaIdAsync(request.PropostaId);

            if (contratacao != null)
                return request.Origem == EfetuarContratacaoCommand.OrigemContratacao.Automatica
                    ? Result<Guid>.Success(contratacao.Id, ResultStatus.Created)
                    : Result<Guid>.Failure(ResultStatus.Conflict, ContratacaoErrors.ContratacaoExistente);


            var propostaResult = await _propostaGateway.GetPropostaByIdAsync(request.PropostaId);

            if (!propostaResult.IsSuccess)
                return Result<Guid>.Failure(propostaResult.Status, propostaResult.Errors);

            if (propostaResult.Data?.Status != StatusProposta.Aprovada)
                return Result<Guid>.Failure(ResultStatus.Conflict, ContratacaoErrors.PropostaNaoAprovada);

            var contratacaoResult = Contratacao.Create(request.PropostaId);

            if (!contratacaoResult.IsSuccess)
                return Result<Guid>.Failure(contratacaoResult.Status, contratacaoResult.Errors);

            await _repository.AddAsync(contratacaoResult.Data);

            await _integrationEventService.AddAsync(
                new ContratacaoEfetuadaEvent(
                    contratacaoResult.Data.Id, 
                    contratacaoResult.Data.PropostaId, 
                    contratacaoResult.Data.DataContratacao, 
                    propostaResult.Data.ContratacaoAutomatica));

            await _unitOfWork.SaveChangesAsync();

            return Result<Guid>.Success(contratacaoResult.Data.Id, ResultStatus.Created);
        }
    }
}
