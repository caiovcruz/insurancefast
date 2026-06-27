namespace InsuranceFast.Outbox
{
    public interface IIntegrationEventService
    {
        Task AddAsync<T>(T integrationEvent);
    }
}
