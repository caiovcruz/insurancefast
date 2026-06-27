using InsuranceFast.Contracts.Events;
using InsuranceFast.ContratacaoService.Application.Ports.In;
using InsuranceFast.Shared.Domain;
using InsuranceFast.Shared.Wrapper;
using Microsoft.Extensions.Logging;

namespace InsuranceFast.ContratacaoService.Application.UseCases
{
    public sealed class ProcessarPropostaRejeitadaUseCase : IProcessarPropostaRejeitadaUseCase
    {
        private readonly ILogger<ProcessarPropostaRejeitadaUseCase> _logger;

        public ProcessarPropostaRejeitadaUseCase(ILogger<ProcessarPropostaRejeitadaUseCase> logger)
        {
            _logger = logger;
        }

        public async Task<Result> ExecuteAsync(PropostaRejeitadaEvent message)
        {
            _logger.LogInformation("Processando proposta rejeitada: {PropostaId}", message.PropostaId);

            await Task.Delay(5000);

            _logger.LogInformation("Proposta rejeitada processada com sucesso: {PropostaId}", message.PropostaId);

            return Result.Success();
        }
    }
}
