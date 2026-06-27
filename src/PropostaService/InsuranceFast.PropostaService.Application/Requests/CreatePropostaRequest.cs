namespace InsuranceFast.PropostaService.Application.Requests
{
    public sealed class CreatePropostaRequest 
    {
        public string NomeSegurado { get; set; } = string.Empty;

        public decimal ValorSegurado { get; set; }

        public bool ContratacaoAutomatica { get; set; }
    }
}
