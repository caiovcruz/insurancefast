using InsuranceFast.PropostaService.Application.DTOs;
using InsuranceFast.PropostaService.Application.Ports.In;
using InsuranceFast.PropostaService.Domain.Repositories;
using InsuranceFast.Shared.Domain;
using InsuranceFast.Shared.Wrapper;
using Microsoft.Extensions.Logging;

namespace InsuranceFast.PropostaService.Application.UseCases
{
    public sealed class GetAllPropostaUseCase : IGetAllPropostaUseCase
    {
        private readonly IPropostaRepository _repository;
        private readonly ILogger<GetAllPropostaUseCase> _logger;

        public GetAllPropostaUseCase(IPropostaRepository repository, ILogger<GetAllPropostaUseCase> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<Result<IEnumerable<PropostaDto>>> ExecuteAsync()
        {
            var propostas = await _repository.GetAllAsync();

            return Result<IEnumerable<PropostaDto>>.Success(
                propostas.Select(x => new PropostaDto
                {
                    Id = x.Id,
                    NomeSegurado = x.NomeSegurado,
                    ValorSegurado = x.ValorSegurado,
                    ContratacaoAutomatica = x.ContratacaoAutomatica,
                    Status = x.Status,
                    DataCriacao = x.DataCriacao
                }));
        }
    }
}
