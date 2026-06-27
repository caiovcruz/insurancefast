using InsuranceFast.Contracts.Events;
using InsuranceFast.Shared.Wrapper;

namespace InsuranceFast.ContratacaoService.Application.Ports.In
{
    public interface IProcessarPropostaAprovadaUseCase
    {
        Task<Result> ExecuteAsync(PropostaAprovadaEvent message);
    }
}
