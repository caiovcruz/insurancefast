using InsuranceFast.PropostaService.Domain.Errors;
using InsuranceFast.Shared.Domain;
using InsuranceFast.Shared.Domain.Enum;
using InsuranceFast.Shared.Wrapper;

namespace InsuranceFast.PropostaService.Domain.Entities
{
    public class Proposta : AggregateRoot
    {
        public string NomeSegurado { get; private set; } = null!;
        public decimal ValorSegurado { get; private set; }
        public bool ContratacaoAutomatica { get; private set; }
        public StatusProposta Status { get; private set; }
        public DateTime DataCriacao { get; private set; }

        private Proposta() { } //EF

        public static Result<Proposta> Create(string nomeSegurado, decimal valorSegurado, bool contratacaoAutomatica)
        {
            if (string.IsNullOrWhiteSpace(nomeSegurado))
                return Result<Proposta>.Failure(ResultStatus.BadRequest, PropostaErrors.NomeObrigatorio);

            if (valorSegurado <= 0)
                return Result<Proposta>.Failure(ResultStatus.BadRequest, PropostaErrors.ValorInvalido);

            var proposta = new Proposta
            {
                Id = Guid.NewGuid(),
                NomeSegurado = nomeSegurado,
                ValorSegurado = valorSegurado,
                ContratacaoAutomatica = contratacaoAutomatica,
                Status = StatusProposta.EmAnalise,
                DataCriacao = DateTime.UtcNow
            };

            return Result<Proposta>.Success(proposta, ResultStatus.Created);
        }

        public Result Aprovar()
        {
            if (Status != StatusProposta.EmAnalise)
                return Result.Failure(ResultStatus.Conflict, PropostaErrors.JaProcessada);


            Status = StatusProposta.Aprovada;

            return Result.Success();
        }

        public Result Rejeitar()
        {
            if (Status != StatusProposta.EmAnalise)
                return Result.Failure(ResultStatus.Conflict, PropostaErrors.JaProcessada);

            Status = StatusProposta.Rejeitada;

            return Result.Success();
        }
    }
}
