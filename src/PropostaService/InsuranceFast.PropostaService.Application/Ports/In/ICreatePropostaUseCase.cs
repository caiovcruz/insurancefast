using InsuranceFast.PropostaService.Application.Requests;
using InsuranceFast.Shared.Wrapper;

namespace InsuranceFast.PropostaService.Application.Ports.In
{
    public interface ICreatePropostaUseCase
    {
        Task<Result<Guid>> ExecuteAsync(CreatePropostaRequest request);
    }
}
