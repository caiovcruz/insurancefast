using InsuranceFast.ContratacaoService.Adapters.Outbound.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace InsuranceFast.ContratacaoService.API.Configurations
{
    public static class DatabaseMigrationConfig
    {
        public static void AddDatabaseMigrationConfig(this WebApplication app)
        {
            ArgumentNullException.ThrowIfNull(nameof(app));

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var context = services.GetRequiredService<ContratacaoDbContext>();
                    if (context.Database.GetPendingMigrations().Any())
                    {
                        context.Database.Migrate();
                    }
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "Ocorreu um erro ao aplicar as migrations no banco de dados.");
                }
            }
        }
    }
}
