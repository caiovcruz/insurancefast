using InsuranceFast.ContratacaoService.Domain.Errors;
using InsuranceFast.Shared.Domain;
using InsuranceFast.Shared.Wrapper;

namespace InsuranceFast.ContratacaoService.Domain.Entities
{
    public class Contratacao : AggregateRoot
    {
        public Guid PropostaId { get; private set; }
        public DateTime DataContratacao { get; private set; }

        private Contratacao() { } //EF

        public static Result<Contratacao> Create(Guid propostaId)
        {
            if (propostaId == Guid.Empty)
                return Result<Contratacao>.Failure(ResultStatus.BadRequest, ContratacaoErrors.PropostaInvalida);

            return Result<Contratacao>.Success(new Contratacao
            {
                Id = Guid.NewGuid(),
                PropostaId = propostaId,
                DataContratacao = DateTime.UtcNow
            }, ResultStatus.Created);
        }
    }
}
