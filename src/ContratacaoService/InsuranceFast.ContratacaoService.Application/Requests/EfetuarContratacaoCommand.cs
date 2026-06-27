namespace InsuranceFast.ContratacaoService.Application.Requests
{
    public sealed class EfetuarContratacaoCommand
    {
        public Guid PropostaId { get; set; }

        public OrigemContratacao Origem { get; set; }

        public enum OrigemContratacao
        {
            Manual,
            Automatica
        }
    }
}
