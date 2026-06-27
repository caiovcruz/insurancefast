using InsuranceFast.Shared.Domain.Enum;

namespace InsuranceFast.ContratacaoService.Application.DTOs
{
    public sealed class PropostaDto
    {
        public Guid Id { get; set; }

        public string NomeSegurado { get; set; } = string.Empty;

        public decimal ValorSegurado { get; set; }

        public bool ContratacaoAutomatica { get; set; }

        public StatusProposta Status { get; set; }

        public DateTime DataCriacao { get; set; }
    }
}
