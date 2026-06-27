using InsuranceFast.Outbox;
using Microsoft.EntityFrameworkCore;

namespace InsuranceFast.PropostaService.Adapters.Repositories
{
    public class OutboxMessageRepository<TContext> : IOutboxMessageRepository
        where TContext : DbContext
    {
        private readonly TContext _context;
        protected readonly DbSet<OutboxMessage> _dbSet;

        public OutboxMessageRepository(TContext context)
        {
            _context = context;
            _dbSet = context.Set<OutboxMessage>();
        }

        public async Task AddAsync(OutboxMessage message)
        {
            await _dbSet.AddAsync(message);
        }

        public Task<List<OutboxMessage>> GetPendingAsync()
        {
            return _dbSet
                .Where(x => x.ProcessedOn == null)
                .ToListAsync();
        }
    }
}
