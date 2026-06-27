using InsuranceFast.PropostaService.Adapters;

namespace InsuranceFast.PropostaService.API.Configurations
{
    public static class DependencyInjectionConfig
    {
        public static void AddDependencyInjectionConfig(this IServiceCollection services, IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(nameof(services));
            ArgumentNullException.ThrowIfNull(nameof(configuration));

            NativeInjectorBootStrapper.RegisterServices(services, configuration);
        }
    }
}
