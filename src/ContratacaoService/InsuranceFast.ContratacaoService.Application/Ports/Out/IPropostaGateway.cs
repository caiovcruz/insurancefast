using InsuranceFast.ContratacaoService.Application.DTOs;
using InsuranceFast.Shared.Wrapper;

namespace InsuranceFast.ContratacaoService.Application.Ports.Out
{
    public interface IPropostaGateway
    {
        Task<Result<PropostaDto?>> GetPropostaByIdAsync(Guid propostaId);
    }
}
