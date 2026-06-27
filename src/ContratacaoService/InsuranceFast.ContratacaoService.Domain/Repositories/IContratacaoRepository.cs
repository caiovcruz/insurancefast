using InsuranceFast.ContratacaoService.Domain.Entities;

namespace InsuranceFast.ContratacaoService.Domain.Repositories
{
    public interface IContratacaoRepository
    {
        Task AddAsync(Contratacao contratacao);
        Task<Contratacao?> GetByPropostaIdAsync(Guid propostaId);
        Task<Contratacao?> GetByIdAsync(Guid id);
        Task<IEnumerable<Contratacao>> GetAllAsync();
    }
}
