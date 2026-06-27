using InsuranceFast.Shared.Domain;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace InsuranceFast.Shared.Exception
{
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, System.Exception exception, CancellationToken cancellationToken)
        {
            var traceId = httpContext.TraceIdentifier;

            _logger.LogError(exception, "Unexpected error. TraceId: {TraceId}", traceId);

            var response = new ErrorResponse
            {
                TraceId = traceId,
                Errors =
                [
                    new Error(
                    "InternalServerError",
                    "Ocorreu um erro inesperado.")
                ]
            };

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

            httpContext.Response.ContentType = "application/json";

            await httpContext.Response.WriteAsync(JsonSerializer.Serialize(response), cancellationToken);

            return true;
        }
    }
}
