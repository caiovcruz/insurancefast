using InsuranceFast.Shared.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace InsuranceFast.ContratacaoService.API.Configurations
{
    public static class MvcConfig
    {
        public static void AddMvcConfig(this IServiceCollection services)
        {
            ArgumentNullException.ThrowIfNull(services, nameof(services));

            services.AddControllers()
                    .AddMvcOptions(options =>
                    {
                        options.ModelBindingMessageProvider.SetValueIsInvalidAccessor(x => $"Parâmetro inválido: O valor '{x}' é inválido.");
                        options.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(x => $"Parâmetro inválido: O campo {x} deve ser um número.");
                        options.ModelBindingMessageProvider.SetMissingBindRequiredValueAccessor(x => $"Parâmetro inválido: Um valor para a propriedade '{x}' não foi fornecido.");
                        options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((x, y) => $"Parâmetro inválido: O valor '{x}' é inválido para {y}.");
                        options.ModelBindingMessageProvider.SetMissingKeyOrValueAccessor(() => "Parâmetro inválido: Um valor e obrigatório.");
                        options.ModelBindingMessageProvider.SetUnknownValueIsInvalidAccessor(x => $"Parâmetro inválido: O valor fornecido e inválido para {x}.");
                        options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(x => $"Parâmetro inválido: O valor '{x}' é inválido.");
                        options.ModelBindingMessageProvider.SetMissingRequestBodyRequiredValueAccessor(() => "Parâmetro inválido: O request body é obrigatório.");
                        options.ModelBindingMessageProvider.SetNonPropertyAttemptedValueIsInvalidAccessor(x => $"Parâmetro inválido: O valor '{x}' é inválido.");
                        options.ModelBindingMessageProvider.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Parâmetro inválido: O valor fornecido é inválido.");
                        options.ModelBindingMessageProvider.SetNonPropertyValueMustBeANumberAccessor(() => "Parâmetro inválido: O campo deve ser um número.");
                    })
                    .AddJsonOptions(options =>
                    {
                        foreach (var converter in SharedJsonOptions.Default.Converters)
                            options.JsonSerializerOptions.Converters.Add(converter);
                    })
                    .ConfigureApiBehaviorOptions(options =>
                    {
                        options.SuppressModelStateInvalidFilter = true;
                    });
        }
    }
}
