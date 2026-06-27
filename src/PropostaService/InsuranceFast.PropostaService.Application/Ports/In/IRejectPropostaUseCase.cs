using InsuranceFast.Shared.Wrapper;

namespace InsuranceFast.PropostaService.Application.Ports.In
{
    public interface IRejectPropostaUseCase
    {
        Task<Result> ExecuteAsync(Guid propostaId);
    }
}
