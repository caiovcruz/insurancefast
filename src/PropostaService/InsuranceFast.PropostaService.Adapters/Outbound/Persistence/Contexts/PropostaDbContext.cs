using InsuranceFast.Outbox;
using InsuranceFast.PropostaService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace InsuranceFast.PropostaService.Adapters.Outbound.Persistence.Contexts
{
    public class PropostaDbContext : DbContext
    {
        public PropostaDbContext(DbContextOptions<PropostaDbContext> options) : base(options)
        {
        }

        public DbSet<Proposta> Propostas => Set<Proposta>();
        public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }
    }
}
