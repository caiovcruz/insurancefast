namespace InsuranceFast.Contracts.Events
{
    public sealed record PropostaAprovadaEvent(Guid PropostaId, DateTime DataAprovacao, bool ContratacaoAutomatica);
}
