using InsuranceFast.ContratacaoService.Application.DTOs;
using InsuranceFast.Shared.Wrapper;

namespace InsuranceFast.ContratacaoService.Application.Ports.In
{
    public interface IGetContratacaoUseCase
    {
        Task<Result<ContratacaoDto?>> ExecuteAsync(Guid propostaId);
    }
}
