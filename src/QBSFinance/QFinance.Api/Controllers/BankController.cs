using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QFinance.Application.Interfaces;
using QFinance.Application.Services;
using QFinance.Domain.Pagination.Filter;
using QFinance.Domain.RequestModels.Bank;

namespace QFinance.Api.Controllers
{
    [Route("api/banks")]
    [ApiController]
    public class BankController : ControllerBase
    {
        private readonly IBankService _bankService;
        private readonly IReqAndResService _reqAndResService;
        public BankController(IBankService bankService, IReqAndResService reqAndResService)
        {
            _bankService = bankService;
            _reqAndResService = reqAndResService;
        }

        // GET: api/banks
        [HttpGet]
        public async Task<IActionResult> GetAllBanks()
        {
            var result = await _bankService.getAllBank();
            return Ok(await _reqAndResService.Success(7001, result));
        }

        // GET: api/banks/5
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetBankById(long id)
        {
            var result = await _bankService.getBankById(id);
            return Ok(await _reqAndResService.Success(7001, result));
        }

        // POST: api/banks
        [HttpPost]
        public async Task<IActionResult> AddBank(BankAddRequestModel model)
        {
            var result = await _bankService.addBank(model);
            return Ok(await _reqAndResService.Success(7001, result));
        }

        // PUT: api/banks/5
        [HttpPut]
        public async Task<IActionResult> UpdateBank(BankUpdateRequestModel model)
        {
            var result = await _bankService.updateBank(model);
            return Ok(await _reqAndResService.Success(7005, result));
        }

        // DELETE: api/banks/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteBank(long id)
        {
            var result = await _bankService.deleteBank(id);
            return Ok(await _reqAndResService.Success(7006, result));
        }

        [HttpGet("filter-with-pagination")]
        public async Task<IActionResult> GetAllCompanyWithPagination([FromQuery] PaginationFilter reqModel)
        {
            var result = await _bankService.FilterWithPagination(reqModel);
            return Ok(await _reqAndResService.Success(6003, result));
        }
    }
}