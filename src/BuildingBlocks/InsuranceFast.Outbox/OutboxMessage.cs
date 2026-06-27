namespace InsuranceFast.Outbox
{
    public sealed class OutboxMessage
    {
        public Guid Id { get; private set; }
        public string Type { get; private set; } = null!;
        public string Payload { get; private set; } = null!;
        public DateTime OccurredOn { get; private set; }
        public DateTime? ProcessedOn { get; private set; }
        public string? Error { get; private set; }

        private OutboxMessage() { }

        public OutboxMessage(string type, string payload)
        {
            Id = Guid.NewGuid();
            Type = type;
            Payload = payload;
            OccurredOn = DateTime.UtcNow;
        }

        public void MarkAsProcessed()
        {
            ProcessedOn = DateTime.UtcNow;
            Error = null;
        }

        public void MarkAsFailed(string error)
        {
            Error = error;
        }
    }
}
