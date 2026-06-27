using InsuranceFast.PropostaService.Domain.Entities;
using InsuranceFast.PropostaService.Domain.Repositories;
using InsuranceFast.Shared.Repository;
using Microsoft.EntityFrameworkCore;
using InsuranceFast.PropostaService.Adapters.Outbound.Persistence.Contexts;

namespace InsuranceFast.PropostaService.Adapters.Outbound.Persistence.Repositories
{
    public class PropostaRepository : BaseRepository<PropostaDbContext, Proposta>, IPropostaRepository
    {
        public PropostaRepository(PropostaDbContext context) : base(context) { }

        public async Task<Proposta?> GetByIdAsync(Guid id)
        {
            return await _context.Propostas.FindAsync(id);
        }

        public async Task<IEnumerable<Proposta>> GetAllAsync()
        {
            return await _context.Propostas.ToListAsync();
        }
    }
}
