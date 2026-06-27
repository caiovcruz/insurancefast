using InsuranceFast.Shared.Wrapper;

namespace InsuranceFast.PropostaService.Application.Ports.In
{
    public interface IApprovePropostaUseCase
    {
        Task<Result> ExecuteAsync(Guid propostaId);
    }
}
