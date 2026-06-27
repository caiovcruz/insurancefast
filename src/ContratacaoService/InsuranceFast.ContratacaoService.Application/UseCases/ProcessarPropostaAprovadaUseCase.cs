using InsuranceFast.Contracts.Events;
using InsuranceFast.ContratacaoService.Application.Ports.In;
using InsuranceFast.ContratacaoService.Application.Requests;
using InsuranceFast.Shared.Domain;
using InsuranceFast.Shared.Wrapper;
using Microsoft.Extensions.Logging;

namespace InsuranceFast.ContratacaoService.Application.UseCases
{
    public sealed class ProcessarPropostaAprovadaUseCase : IProcessarPropostaAprovadaUseCase
    {
        private readonly IEfetuarContratacaoUseCase _efetuarContratacaoUseCase;
        private readonly ILogger<ProcessarPropostaAprovadaUseCase> _logger;

        public ProcessarPropostaAprovadaUseCase(IEfetuarContratacaoUseCase efetuarContratacaoUseCase, ILogger<ProcessarPropostaAprovadaUseCase> logger)
        {
            _efetuarContratacaoUseCase = efetuarContratacaoUseCase;
            _logger = logger;
        }

        public async Task<Result> ExecuteAsync(PropostaAprovadaEvent message)
        {
            _logger.LogInformation("Processando proposta aprovada: {PropostaId}, contratação automática: {ContratacaoAutomatica}",
            message.PropostaId, message.ContratacaoAutomatica ? "SIM" : "NÃO");

            if (message.ContratacaoAutomatica)
            {
                _logger.LogInformation("Processando contratação automática da proposta: {PropostaId}", message.PropostaId);

                var contratacaoResult = await _efetuarContratacaoUseCase.ExecuteAsync(new Requests.EfetuarContratacaoCommand
                {
                    PropostaId = message.PropostaId,
                    Origem = EfetuarContratacaoCommand.OrigemContratacao.Automatica
                });

                _logger.LogInformation("Resultado da contratação automática para a proposta {PropostaId}: {IsSuccess}",
                    message.PropostaId, contratacaoResult.IsSuccess ? "SUCESSO" : "FALHA");
            }

            await Task.Delay(2000);

            _logger.LogInformation("Proposta aprovada processada com sucesso: {PropostaId}", message.PropostaId);

            return Result.Success();
        }
    }
}
