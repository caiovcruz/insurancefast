using InsuranceFast.Outbox;
using InsuranceFast.PropostaService.Adapters.Outbound.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace InsuranceFast.PropostaService.Adapters.Outbound.BackgroundServices
{
    public sealed class PropostaOutboxPublisherService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PropostaOutboxPublisherService> _logger;

        public PropostaOutboxPublisherService(IServiceScopeFactory scopeFactory, ILogger<PropostaOutboxPublisherService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();

                var db = scope.ServiceProvider.GetRequiredService<PropostaDbContext>();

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
