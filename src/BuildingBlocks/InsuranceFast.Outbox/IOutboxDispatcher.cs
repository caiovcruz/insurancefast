namespace InsuranceFast.Outbox
{
    public interface IOutboxDispatcher
    {
        Task DispatchAsync(OutboxMessage message);
    }
}
