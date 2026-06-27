using InsuranceFast.PropostaService.Domain.Entities;

namespace InsuranceFast.PropostaService.Domain.Repositories
{
    public interface IPropostaRepository
    {
        Task AddAsync(Proposta proposta);
        Task<Proposta?> GetByIdAsync(Guid id);
        Task<IEnumerable<Proposta>> GetAllAsync();
        void Update(Proposta proposta);
    }
}
