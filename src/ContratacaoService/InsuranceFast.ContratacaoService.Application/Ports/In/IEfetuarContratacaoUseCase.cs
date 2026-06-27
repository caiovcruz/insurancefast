using InsuranceFast.ContratacaoService.Application.Requests;
using InsuranceFast.Shared.Wrapper;

namespace InsuranceFast.ContratacaoService.Application.Ports.In
{
    public interface IEfetuarContratacaoUseCase
    {
        Task<Result<Guid>> ExecuteAsync(EfetuarContratacaoCommand request);
    }
}
