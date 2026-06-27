using InsuranceFast.ContratacaoService.Application.DTOs;
using InsuranceFast.ContratacaoService.Application.Ports.In;
using InsuranceFast.ContratacaoService.Domain.Repositories;
using InsuranceFast.Shared.Domain;
using InsuranceFast.Shared.Wrapper;
using Microsoft.Extensions.Logging;

namespace InsuranceFast.ContratacaoService.Application.UseCases
{
    public sealed class GetAllContratacaoUseCase : IGetAllContratacaoUseCase
    {
        private readonly IContratacaoRepository _repository;
        private readonly ILogger<GetAllContratacaoUseCase> _logger;

        public GetAllContratacaoUseCase(IContratacaoRepository repository, ILogger<GetAllContratacaoUseCase> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<Result<IEnumerable<ContratacaoDto>?>> ExecuteAsync()
        {
            var contratacoes = await _repository.GetAllAsync();

            return Result<IEnumerable<ContratacaoDto>?>.Success(
                contratacoes?.Select(x => new ContratacaoDto
                {
                    Id = x.Id,
                    PropostaId = x.PropostaId,
                    DataContratacao = x.DataContratacao
                }));
        }
    }
}
