using RabbitMQ.Client;

namespace InsuranceFast.Messaging.Interfaces
{
    public interface IRabbitMqTopology
    {
        Task ConfigureAsync(CancellationToken cancellationToken = default);
    }
}
