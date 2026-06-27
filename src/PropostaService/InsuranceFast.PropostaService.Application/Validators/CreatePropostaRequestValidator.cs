using FluentValidation;
using InsuranceFast.PropostaService.Application.Requests;

namespace InsuranceFast.PropostaService.Application.Validators
{
    public class CreatePropostaRequestValidator : AbstractValidator<CreatePropostaRequest>
    {
        public CreatePropostaRequestValidator()
        {
            RuleFor(x => x.NomeSegurado)
                .NotEmpty()
                    .WithMessage("Parâmetro inválido: [nomeSegurado] não pode ser null ou vazio")
                .MinimumLength(3)
                    .WithMessage("Parâmetro inválido: [nome] deve conter no mínimo 3 caracteres");

            RuleFor(x => x.ValorSegurado)
                .GreaterThan(0)
                    .WithMessage("Parâmetro inválido: [valorSegurado] deve ser maior que zero");
        }
    }
}
