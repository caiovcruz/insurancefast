using InsuranceFast.PropostaService.Application.Requests;
using Microsoft.AspNetCore.Mvc;
using InsuranceFast.Shared.Wrapper;
using InsuranceFast.PropostaService.Application.Ports.In;

namespace InsuranceFast.PropostaService.API.Controllers
{
    [ApiController]
    [Route("api/propostas")]
    public sealed class PropostasController : ControllerBase
    {
        private readonly ICreatePropostaUseCase _create;
        private readonly IGetAllPropostaUseCase _getAll;
        private readonly IGetPropostaUseCase _get;
        private readonly IApprovePropostaUseCase _approve;
        private readonly IRejectPropostaUseCase _reject;

        public PropostasController(
            ICreatePropostaUseCase create,
            IGetAllPropostaUseCase getAll,
            IGetPropostaUseCase get,
            IApprovePropostaUseCase approve,
            IRejectPropostaUseCase reject)
        {
            _create = create;
            _getAll = getAll;
            _get = get;
            _approve = approve;
            _reject = reject;
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreatePropostaRequest request)
        {
            var result = await _create.ExecuteAsync(request);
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

        [HttpPatch("{id}/approve")]
        public async Task<IActionResult> Approve(Guid id)
        {
            var result = await _approve.ExecuteAsync(id);
            return result.ToActionResult();
        }

        [HttpPatch("{id}/reject")]
        public async Task<IActionResult> Reject(Guid id)
        {
            var result = await _reject.ExecuteAsync(id);
            return result.ToActionResult();
        }
    }
}
