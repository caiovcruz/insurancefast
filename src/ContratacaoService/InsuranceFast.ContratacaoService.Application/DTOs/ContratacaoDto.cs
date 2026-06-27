namespace InsuranceFast.ContratacaoService.Application.DTOs
{
    public sealed class ContratacaoDto
    {
        public Guid Id { get; set; }

        public Guid PropostaId { get; set; }

        public DateTime DataContratacao { get; set; }
    }
}
