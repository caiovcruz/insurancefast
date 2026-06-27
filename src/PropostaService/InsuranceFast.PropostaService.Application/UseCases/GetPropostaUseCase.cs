using InsuranceFast.PropostaService.Application.DTOs;
using InsuranceFast.PropostaService.Application.Ports.In;
using InsuranceFast.PropostaService.Domain.Errors;
using InsuranceFast.PropostaService.Domain.Repositories;
using InsuranceFast.Shared.Domain;
using InsuranceFast.Shared.Wrapper;
using Microsoft.Extensions.Logging;

namespace InsuranceFast.PropostaService.Application.UseCases
{
    public sealed class GetPropostaUseCase : IGetPropostaUseCase
    {
        private readonly IPropostaRepository _repository;
        private readonly ILogger<GetPropostaUseCase> _logger;

        public GetPropostaUseCase(IPropostaRepository repository, ILogger<GetPropostaUseCase> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<Result<PropostaDto?>> ExecuteAsync(Guid propostaId)
        {
            var proposta = await _repository.GetByIdAsync(propostaId);

            if (proposta == null)
                return Result<PropostaDto?>.Failure(ResultStatus.NotFound, PropostaErrors.NaoEncontrada);

            return Result<PropostaDto?>.Success(new PropostaDto
            {
                Id = proposta.Id,
                NomeSegurado = proposta.NomeSegurado,
                ValorSegurado = proposta.ValorSegurado,
                ContratacaoAutomatica = proposta.ContratacaoAutomatica,
                Status = proposta.Status,
                DataCriacao = proposta.DataCriacao
            });
        }
    }
}
