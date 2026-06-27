using InsuranceFast.Contracts.Events;
using InsuranceFast.Shared.Wrapper;

namespace InsuranceFast.ContratacaoService.Application.Ports.In
{
    public interface IProcessarContratacaoEfetuadaUseCase
    {
        Task<Result> ExecuteAsync(ContratacaoEfetuadaEvent message);
    }
}
