using InsuranceFast.ContratacaoService.Application.DTOs;
using InsuranceFast.Shared.Wrapper;

namespace InsuranceFast.ContratacaoService.Application.Ports.In
{
    public interface IGetAllContratacaoUseCase
    {
        Task<Result<IEnumerable<ContratacaoDto>?>> ExecuteAsync();
    }
}
