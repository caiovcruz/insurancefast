using InsuranceFast.Shared.Domain;

namespace InsuranceFast.PropostaService.Domain.Errors
{
    public static class PropostaErrors
    {
        public static readonly Error NomeObrigatorio =
            new("Proposta.NomeObrigatorio",
                "Nome do segurado é obrigatório.");

        public static readonly Error ValorInvalido =
            new("Proposta.ValorInvalido",
                "Valor segurado deve ser maior que zero.");

        public static readonly Error JaProcessada =
            new("Proposta.JaProcessada",
                "Proposta já foi processada.");

        public static readonly Error NaoEncontrada =
            new("Proposta.NaoEncontrada",
                "Proposta não encontrada.");
    }
}
