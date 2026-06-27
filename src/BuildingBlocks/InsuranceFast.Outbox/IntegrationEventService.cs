using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace InsuranceFast.Outbox
{
    public class IntegrationEventService<TContext> : IIntegrationEventService
        where TContext : DbContext
    {
        private readonly TContext _context;
        private readonly DbSet<OutboxMessage> _dbSet;

        public IntegrationEventService(TContext context)
        {
            _context = context;
            _dbSet = context.Set<OutboxMessage>();
        }

        public async Task AddAsync<T>(T integrationEvent) =>
            await _dbSet.AddAsync(new OutboxMessage(typeof(T).Name, JsonSerializer.Serialize(integrationEvent)));
    }
}
