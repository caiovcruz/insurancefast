using InsuranceFast.ContratacaoService.Domain.Entities;
using InsuranceFast.ContratacaoService.Domain.Repositories;
using InsuranceFast.Shared.Repository;
using Microsoft.EntityFrameworkCore;
using InsuranceFast.ContratacaoService.Adapters.Outbound.Persistence.Contexts;

namespace InsuranceFast.ContratacaoService.Adapters.Outbound.Persistence.Repositories
{
    public class ContratacaoRepository : BaseRepository<ContratacaoDbContext, Contratacao>, IContratacaoRepository
    {
        public ContratacaoRepository(ContratacaoDbContext context) : base(context) { }

        public async Task<Contratacao?> GetByPropostaIdAsync(Guid propostaId)
        {
            return await _context.Contratacoes.AsNoTracking().FirstOrDefaultAsync(x => x.PropostaId == propostaId);
        }

        public async Task<Contratacao?> GetByIdAsync(Guid id)
        {
            return await _context.Contratacoes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<Contratacao>> GetAllAsync()
        {
            return await _context.Contratacoes.AsNoTracking().ToListAsync();
        }
    }
}
