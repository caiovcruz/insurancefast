using InsuranceFast.PropostaService.Application.Ports.In;
using InsuranceFast.PropostaService.Application.Requests;
using InsuranceFast.PropostaService.Domain.Entities;
using InsuranceFast.PropostaService.Domain.Repositories;
using InsuranceFast.Shared.Domain;
using InsuranceFast.Shared.Repository.Interfaces;
using InsuranceFast.Shared.Wrapper;
using Microsoft.Extensions.Logging;

namespace InsuranceFast.PropostaService.Application.UseCases
{
    public sealed class CreatePropostaUseCase : ICreatePropostaUseCase
    {
        private readonly IPropostaRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreatePropostaUseCase> _logger;

        public CreatePropostaUseCase(IPropostaRepository repository, IUnitOfWork unitOfWork, ILogger<CreatePropostaUseCase> logger)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<Result<Guid>> ExecuteAsync(CreatePropostaRequest request)
        {
            var propostaResult = Proposta.Create(request.NomeSegurado, request.ValorSegurado, request.ContratacaoAutomatica);

            if (!propostaResult.IsSuccess)
                return Result<Guid>.Failure(propostaResult.Status, propostaResult.Errors);

            await _repository.AddAsync(propostaResult.Data!);
            await _unitOfWork.SaveChangesAsync();

            return Result<Guid>.Success(propostaResult.Data!.Id, ResultStatus.Created);
        }
    }
}
