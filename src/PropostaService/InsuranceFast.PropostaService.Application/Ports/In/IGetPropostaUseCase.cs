using InsuranceFast.PropostaService.Application.DTOs;
using InsuranceFast.Shared.Wrapper;

namespace InsuranceFast.PropostaService.Application.Ports.In
{
    public interface IGetPropostaUseCase
    {
        Task<Result<PropostaDto?>> ExecuteAsync(Guid propostaId);
    }
}
