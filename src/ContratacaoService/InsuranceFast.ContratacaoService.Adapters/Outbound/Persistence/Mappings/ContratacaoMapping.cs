using InsuranceFast.ContratacaoService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InsuranceFast.ContratacaoService.Adapters.Outbound.Persistence.Mappings
{
    public class ContratacaoMapping : IEntityTypeConfiguration<Contratacao>
    {
        public void Configure(EntityTypeBuilder<Contratacao> builder)
        {
            builder.ToTable("Contratacoes");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.PropostaId)
                    .IsRequired();

            builder.Property(p => p.DataContratacao)
                    .IsRequired();

            builder.HasIndex(p => p.PropostaId)
                    .IsUnique();
        }
    }
}
