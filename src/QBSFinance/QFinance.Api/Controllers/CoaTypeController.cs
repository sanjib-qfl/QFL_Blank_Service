using Microsoft.AspNetCore.Mvc;
using QFinance.Application.Interfaces;
using QFinance.Domain.RequestModels.ChartOfAccountType;

namespace QFinance.Api.Controllers
{
    [Route("api/coa-types")]
    [ApiController]
    public class CoaTypeController : ControllerBase
    {
        private readonly ICoaTypeService _coaTypeService;
        private readonly IReqAndResService _reqAndResService;
        public CoaTypeController(ICoaTypeService coaTypeService, IReqAndResService reqAndResService)
        {
            _coaTypeService = coaTypeService;
            _reqAndResService = reqAndResService;
        }

        // GET: api/coa-types
        [HttpGet]
        public async Task<IActionResult> GetAllCoaTypes()
        {
            var result = await _coaTypeService.getAllCoaType();
            return Ok(await _reqAndResService.Success(7001, result));
        }

        // GET: api/coa-types/5
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetCoaTypeById(long id)
        {
            var result = await _coaTypeService.getCoaTypeById(id);
            return Ok(await _reqAndResService.Success(7001, result));
        }

        // POST: api/coa-types
        [HttpPost]
        public async Task<IActionResult> AddCoaType([FromBody] CoaTypeAddRequestModel model)
        {
            var result = await _coaTypeService.addCoaType(model);
            return Ok(await _reqAndResService.Success(7001, result));
        }

        // PUT: api/coa-types/5
        [HttpPut]
        public async Task<IActionResult> UpdateCoaType(CoaTypeUpdateRequestModel model)
        {
            var result = await _coaTypeService.updateCoaType(model);
            return Ok(await _reqAndResService.Success(7005, result));
        }

        // DELETE: api/coa-types/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteCoaType(long id)
        {
            var result = await _coaTypeService.deleteCoaType(id);
            return Ok(await _reqAndResService.Success(7006, result));
        }
    }
}