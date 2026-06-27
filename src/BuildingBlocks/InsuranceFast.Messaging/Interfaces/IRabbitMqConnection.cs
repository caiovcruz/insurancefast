using RabbitMQ.Client;

namespace InsuranceFast.Messaging.Interfaces
{
    public interface IRabbitMqConnection : IAsyncDisposable
    {
        Task<IConnection> GetConnectionAsync(CancellationToken cancellationToken = default);
    }
}
