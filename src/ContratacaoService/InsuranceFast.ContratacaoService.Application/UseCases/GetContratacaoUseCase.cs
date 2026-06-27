using InsuranceFast.ContratacaoService.Application.DTOs;
using InsuranceFast.ContratacaoService.Application.Ports.In;
using InsuranceFast.ContratacaoService.Domain.Repositories;
using InsuranceFast.Shared.Domain;
using InsuranceFast.Shared.Wrapper;
using Microsoft.Extensions.Logging;

namespace InsuranceFast.ContratacaoService.Application.UseCases
{
    public sealed class GetContratacaoUseCase : IGetContratacaoUseCase
    {
        private readonly IContratacaoRepository _repository;
        private readonly ILogger<GetContratacaoUseCase> _logger;

        public GetContratacaoUseCase(IContratacaoRepository repository, ILogger<GetContratacaoUseCase> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<Result<ContratacaoDto?>> ExecuteAsync(Guid contratacaoId)
        {
            var contratacao = await _repository.GetByIdAsync(contratacaoId);

            if (contratacao == null)
                return Result<ContratacaoDto?>.Success(null, ResultStatus.NotFound);

            return Result<ContratacaoDto?>.Success(new ContratacaoDto
            {
                Id = contratacao.Id,
                PropostaId = contratacao.PropostaId,
                DataContratacao = contratacao.DataContratacao
            });
        }
    }
}
