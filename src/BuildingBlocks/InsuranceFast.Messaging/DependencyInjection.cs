using InsuranceFast.Messaging.Configurations;
using InsuranceFast.Messaging.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InsuranceFast.Messaging
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddRabbitMq(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));

            services.AddSingleton<IRabbitMqConnection, RabbitMqConnection>();

            services.AddSingleton<IRabbitMqTopology, RabbitMqTopology>();

            services.AddSingleton<IMessagePublisher, RabbitMqPublisher>();

            return services;
        }

        public static async Task AddRabbitMqTopologyAsync(this WebApplication app)
        {
            ArgumentNullException.ThrowIfNull(nameof(app));

            using var scope = app.Services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<IRabbitMqTopology>().ConfigureAsync();
        }
    }
}
