using Microsoft.AspNetCore.Mvc;
using QFinance.Application.Interfaces;
using QFinance.Domain.RequestModels.ChartOfAccount;

namespace QFinance.Api.Controllers
{
    [Route("api/coa")]
    [ApiController]
    public class CoaController : ControllerBase
    {
        private readonly ICoaService _coaService;
        private readonly IReqAndResService _reqAndResService;
        public CoaController(ICoaService coaService, IReqAndResService reqAndResService)
        {
            _coaService = coaService;
            _reqAndResService = reqAndResService;
        }

        // GET: api/coa
        [HttpGet]
        public async Task<IActionResult> GetAllCoas()
        {
            var result = await _coaService.getAllCoa();
            return Ok(await _reqAndResService.Success(7001, result));
        }

        // GET: api/coa/5
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetCoaById(long id)
        {
            var result = await _coaService.getCoaById(id);
            return Ok(await _reqAndResService.Success(7001, result));
        }

        // POST: api/coa
        [HttpPost]
        public async Task<IActionResult> AddCoa([FromBody] CoaAddRequestModel model)
        {
            var result = await _coaService.addCoa(model);
            return Ok(await _reqAndResService.Success(7001, result));
        }

        // PUT: api/coa/5
        [HttpPut]
        public async Task<IActionResult> UpdateCoa(CoaUpdateRequestModel model)
        {
            var result = await _coaService.updateCoa(model);
            return Ok(await _reqAndResService.Success(7005, result));
        }

        // DELETE: api/coa/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteCoa(long id)
        {
            var result = await _coaService.deleteCoa(id);
            return Ok(await _reqAndResService.Success(7006, result));
        }
    }
}