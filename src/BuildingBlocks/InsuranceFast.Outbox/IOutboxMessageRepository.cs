namespace InsuranceFast.Outbox
{
    public interface IOutboxMessageRepository
    {
        Task AddAsync(OutboxMessage message);

        Task<List<OutboxMessage>> GetPendingAsync();
    }
}
