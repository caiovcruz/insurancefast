using InsuranceFast.PropostaService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InsuranceFast.PropostaService.Adapters.Outbound.Persistence.Mappings
{
    public class PropostaMapping : IEntityTypeConfiguration<Proposta>
    {
        public void Configure(EntityTypeBuilder<Proposta> builder)
        {
            builder.ToTable("Propostas");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.NomeSegurado)
                    .HasMaxLength(200)
                    .IsRequired();

            builder.Property(p => p.ValorSegurado)
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();

            builder.Property(p => p.ContratacaoAutomatica)
                   .IsRequired();

            builder.Property(p => p.Status)
                    .HasConversion<string>()
                    .HasMaxLength(20)
                    .IsRequired();

            builder.Property(p => p.DataCriacao)
                    .IsRequired();
        }
    }
}
