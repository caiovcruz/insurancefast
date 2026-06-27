using InsuranceFast.Contracts.Events;
using InsuranceFast.ContratacaoService.Application.Ports.In;
using InsuranceFast.Shared.Wrapper;
using Microsoft.Extensions.Logging;

namespace InsuranceFast.ContratacaoService.Application.UseCases
{
    public sealed class ProcessarContratacaoEfetuadaUseCase : IProcessarContratacaoEfetuadaUseCase
    {
        private readonly ILogger<ProcessarContratacaoEfetuadaUseCase> _logger;

        public ProcessarContratacaoEfetuadaUseCase(ILogger<ProcessarContratacaoEfetuadaUseCase> logger)
        {
            _logger = logger;
        }

        public async Task<Result> ExecuteAsync(ContratacaoEfetuadaEvent message)
        {
            _logger.LogInformation("Processando contratação efetuada: {PropostaId}", message.PropostaId);

            await Task.Delay(5000);

            _logger.LogInformation("Contratação efetuada processada com sucesso: {PropostaId}", message.PropostaId);

            return Result.Success();
        }
    }
}
