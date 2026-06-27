using FluentValidation;
using InsuranceFast.ContratacaoService.Application.Requests;

namespace InsuranceFast.ContratacaoService.Application.Validators
{
    public class EfetuarContratacaoRequestValidator : AbstractValidator<EfetuarContratacaoRequest>
    {
        public EfetuarContratacaoRequestValidator()
        {
            RuleFor(x => x.PropostaId)
                .NotEmpty()
                    .WithMessage("Parâmetro inválido: [propostaId] não pode ser null ou vazio");
        }
    }
}
