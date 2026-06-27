using InsuranceFast.ContratacaoService.Domain.Entities;
using InsuranceFast.Outbox;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace InsuranceFast.ContratacaoService.Adapters.Outbound.Persistence.Contexts
{
    public class ContratacaoDbContext : DbContext
    {
        public ContratacaoDbContext(DbContextOptions<ContratacaoDbContext> options) : base(options)
        {
        }

        public DbSet<Contratacao> Contratacoes => Set<Contratacao>();
        public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }
    }
}
