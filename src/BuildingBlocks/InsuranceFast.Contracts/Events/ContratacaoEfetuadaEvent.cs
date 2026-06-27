namespace InsuranceFast.Contracts.Events
{
    public sealed record ContratacaoEfetuadaEvent(Guid ContratacaoId, Guid PropostaId, DateTime DataContratacao, bool ContratacaoAutomatica);
}
