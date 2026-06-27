using InsuranceFast.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using InsuranceFast.ContratacaoService.Adapters.Outbound.Persistence.Contexts;

namespace InsuranceFast.ContratacaoService.Adapters.Outbound.BackgroundServices
{
    public sealed class ContratacaoOutboxPublisherService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ContratacaoOutboxPublisherService> _logger;

        public ContratacaoOutboxPublisherService(IServiceScopeFactory scopeFactory, ILogger<ContratacaoOutboxPublisherService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();

                var db = scope.ServiceProvider.GetRequiredService<ContratacaoDbContext>();

                var dispatcher = scope.ServiceProvider.GetRequiredService<IOutboxDispatcher>();

                var messages =
                    await db.OutboxMessages
                        .Where(x => x.ProcessedOn == null)
                        .OrderBy(x => x.OccurredOn)
                        .Take(20)
                        .ToListAsync(stoppingToken);

                foreach (var message in messages)
                {
                    try
                    {
                        await dispatcher.DispatchAsync(message);
                        message.MarkAsProcessed();
                    }
                    catch (Exception ex)
                    {
                        message.MarkAsFailed(ex.Message);

                        _logger.LogError(ex, "Erro ao publicar outbox {Id}", message.Id);
                    }
                }

                await db.SaveChangesAsync(stoppingToken);

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}
