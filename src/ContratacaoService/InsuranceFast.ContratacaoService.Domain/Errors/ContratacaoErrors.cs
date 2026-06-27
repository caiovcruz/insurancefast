using InsuranceFast.Shared.Domain;

namespace InsuranceFast.ContratacaoService.Domain.Errors
{
    public static class ContratacaoErrors
    {
        public static readonly Error PropostaInvalida =
            new("Contratacao.PropostaInvalida",
                "A proposta informada é inválida.");

        public static readonly Error PropostaNaoAprovada =
            new("Contratacao.PropostaNaoAprovada",
                "A proposta ainda não foi aprovada.");

        public static readonly Error ContratacaoExistente =
            new("Contratacao.Existente",
                "A proposta já foi contratada.");
    }
}
