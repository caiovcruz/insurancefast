using InsuranceFast.PropostaService.Application.DTOs;
using InsuranceFast.Shared.Wrapper;

namespace InsuranceFast.PropostaService.Application.Ports.In
{
    public interface IGetAllPropostaUseCase
    {
        Task<Result<IEnumerable<PropostaDto>>> ExecuteAsync();
    }
}
