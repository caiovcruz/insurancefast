using InsuranceFast.ContratacaoService.Application.DTOs;
using InsuranceFast.ContratacaoService.Application.Ports.Out;
using InsuranceFast.ContratacaoService.Domain.Errors;
using InsuranceFast.Shared.Domain;
using InsuranceFast.Shared.Serialization;
using InsuranceFast.Shared.Wrapper;
using System.Net;
using System.Net.Http.Json;

namespace InsuranceFast.ContratacaoService.Adapters.Gateways
{
    public class PropostaGateway : IPropostaGateway
    {
        private readonly HttpClient _httpClient;

        public PropostaGateway(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Result<PropostaDto?>> GetPropostaByIdAsync(Guid propostaId)
        {
            var response = await _httpClient.GetAsync($"/api/propostas/{propostaId}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return Result<PropostaDto?>.Failure(ResultStatus.NotFound, ContratacaoErrors.PropostaInvalida);

            if (!response.IsSuccessStatusCode)
                Result<PropostaDto>.Failure(ResultStatus.Error, new Error("PropostaGateway.Error", "Erro ao consultar proposta."));

            var proposta = await response.Content.ReadFromJsonAsync<PropostaDto>(SharedJsonOptions.Default);
            return Result<PropostaDto?>.Success(proposta!);
        }
    }
}
