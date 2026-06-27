using InsuranceFast.Shared.Domain;

namespace InsuranceFast.Shared.Exception
{
    public sealed class ErrorResponse
    {
        public string TraceId { get; init; } = string.Empty;
        public List<Error> Errors { get; init; } = [];
    }
}
