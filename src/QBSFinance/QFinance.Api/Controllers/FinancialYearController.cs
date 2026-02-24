using Microsoft.AspNetCore.Mvc;
using QFinance.Application.Interfaces;
using QFinance.Domain.RequestModels.FinancialYear;

namespace QFinance.Api.Controllers
{
    [Route("api/financial-years")]
    [ApiController]
    public class FinancialYearController : ControllerBase
    {
        private readonly IFinancialYearService _financialYearService;
        private readonly IReqAndResService _reqAndResService;

        public FinancialYearController(
            IFinancialYearService financialYearService,
            IReqAndResService reqAndResService)
        {
            _financialYearService = financialYearService;
            _reqAndResService = reqAndResService;
        }

        // GET: api/financial-years
        [HttpGet]
        public async Task<IActionResult> GetAllFinancialYears()
        {
            var result = await _financialYearService.getAllFinancialYear();
            return Ok(await _reqAndResService.Success(7101, result));
        }

        // GET: api/financial-years/5
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetFinancialYearById(long id)
        {
            var result = await _financialYearService.getFinancialYearById(id);
            return Ok(await _reqAndResService.Success(7101, result));
        }

        // POST: api/financial-years
        [HttpPost]
        public async Task<IActionResult> AddFinancialYear(FinancialYearAddRequestModel model)
        {
            var result = await _financialYearService.addFinancialYear(model);
            return Ok(await _reqAndResService.Success(7101, result));
        }

        // PUT: api/financial-years
        [HttpPut]
        public async Task<IActionResult> UpdateFinancialYear(FinancialYearUpdateRequestModel model)
        {
            var result = await _financialYearService.updateFinancialYear(model);
            return Ok(await _reqAndResService.Success(7105, result));
        }

        // DELETE: api/financial-years/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteFinancialYear(long id)
        {
            var result = await _financialYearService.deleteFinancialYear(id);
            return Ok(await _reqAndResService.Success(7106, result));
        }
    }
}