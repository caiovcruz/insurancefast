using InsuranceFast.Contracts.Events;
using InsuranceFast.Shared.Wrapper;

namespace InsuranceFast.ContratacaoService.Application.Ports.In
{
    public interface IProcessarPropostaRejeitadaUseCase
    {
        Task<Result> ExecuteAsync(PropostaRejeitadaEvent message);
    }
}
