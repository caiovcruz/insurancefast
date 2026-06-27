using InsuranceFast.ContratacaoService.Application.Ports.In;
using InsuranceFast.ContratacaoService.Application.Requests;
using InsuranceFast.Shared.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceFast.ContratacaoService.API.Controllers
{
    [ApiController]
    [Route("api/contratacoes")]
    public sealed class ContratacoesController
    : ControllerBase
    {
        private readonly IEfetuarContratacaoUseCase _contratar;
        private readonly IGetAllContratacaoUseCase _getAll;
        private readonly IGetContratacaoUseCase _get;

        public ContratacoesController(
            IEfetuarContratacaoUseCase contratar,
            IGetAllContratacaoUseCase getAll,
            IGetContratacaoUseCase get)
        {
            _contratar = contratar;
            _getAll = getAll;
            _get = get;
        }

        [HttpPost]
        public async Task<IActionResult> Post(EfetuarContratacaoRequest request)
        {
            var command = new EfetuarContratacaoCommand
            {
                PropostaId = request.PropostaId,
                Origem = EfetuarContratacaoCommand.OrigemContratacao.Manual
            };

            var result = await _contratar.ExecuteAsync(command);
            return result.ToActionResult();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _getAll.ExecuteAsync();
            return result.ToActionResult();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _get.ExecuteAsync(id);
            return result.ToActionResult();
        }
    }
}
