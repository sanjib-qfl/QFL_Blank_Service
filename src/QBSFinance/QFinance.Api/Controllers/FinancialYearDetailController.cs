using Microsoft.AspNetCore.Mvc;
using QFinance.Application.Interfaces;
using QFinance.Domain.RequestModels.FinancialYearDetail;

namespace QFinance.Api.Controllers
{
    [Route("api/financial-year-details")]
    [ApiController]
    public class FinancialYearDetailController : ControllerBase
    {
        private readonly IFinancialYearDetailService _financialYearDetailService;
        private readonly IReqAndResService _reqAndResService;

        public FinancialYearDetailController(
            IFinancialYearDetailService financialYearDetailService,
            IReqAndResService reqAndResService)
        {
            _financialYearDetailService = financialYearDetailService;
            _reqAndResService = reqAndResService;
        }

        // GET: api/financial-year-details
        [HttpGet]
        public async Task<IActionResult> GetAllFinancialYearDetails()
        {
            var result = await _financialYearDetailService.getAllFinancialYearDetail();
            return Ok(await _reqAndResService.Success(7201, result));
        }

        // GET: api/financial-year-details/5
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetFinancialYearDetailById(long id)
        {
            var result = await _financialYearDetailService.getFinancialYearDetailById(id);
            return Ok(await _reqAndResService.Success(7201, result));
        }

        // POST: api/financial-year-details
        [HttpPost]
        public async Task<IActionResult> AddFinancialYearDetail(FinancialYearDetailAddRequestModel model)
        {
            var result = await _financialYearDetailService.addFinancialYearDetail(model);
            return Ok(await _reqAndResService.Success(7202, result));
        }

        // PUT: api/financial-year-details
        [HttpPut]
        public async Task<IActionResult> UpdateFinancialYearDetail(FinancialYearDetailUpdateRequestModel model)
        {
            var result = await _financialYearDetailService.updateFinancialYearDetail(model);
            return Ok(await _reqAndResService.Success(7205, result));
        }

        // DELETE: api/financial-year-details/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteFinancialYearDetail(long id)
        {
            var result = await _financialYearDetailService.deleteFinancialYearDetail(id);
            return Ok(await _reqAndResService.Success(7206, result));
        }
    }
}