using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QFinance.Application.Interfaces;
using QFinance.Domain.Pagination.Filter;
using QFinance.Domain.RequestModels.BankAccount;

namespace QFinance.Api.Controllers
{
    [Route("api/bank-accounts")]
    [ApiController]
    public class BankAccountController : ControllerBase
    {
        private readonly IBankAccountService _bankAccountService;
        private readonly IReqAndResService _reqAndResService;

        public BankAccountController(IReqAndResService reqAndResService,IBankAccountService bankAccountService)
        {
            _reqAndResService = reqAndResService;
            _bankAccountService = bankAccountService;
        }

        // GET: api/bank-accounts
        [HttpGet]
        public async Task<IActionResult> GetAllBankAccount()
        {
            var result = await _bankAccountService.getAllBankAccount();
            return Ok(await _reqAndResService.Success(8001, result));
        }

        [HttpGet("filter-with-pagination")]
        public async Task<IActionResult> GetAllCompanyWithPagination([FromQuery] PaginationFilter reqModel)
        {
            var result = await _bankAccountService.FilterWithPagination(reqModel);
            return Ok(await _reqAndResService.Success(6003, result));
        }

        // GET: api/bank-accounts/5
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetBankAccountById(long id)
        {
            var result = await _bankAccountService.getBankAccountById(id);
            return Ok(await _reqAndResService.Success(8001, result));
        }

        // POST: api/bank-accounts
        [HttpPost]
        public async Task<IActionResult> AddBankAccount([FromBody] BankAccountAddRequestModel model)
        {
            var result = await _bankAccountService.addBankAccount(model);
            return Ok(await _reqAndResService.Success(8001, result));
        }

        // PUT: api/bank-accounts
        [HttpPut]
        public async Task<IActionResult> UpdateBankAccount([FromBody] BankAccountUpdateRequestModel model)
        {
            var result = await _bankAccountService.updateBankAccount(model);
            return Ok(await _reqAndResService.Success(8005, result));
        }

        // DELETE: api/bank-accounts/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteBankAccount(long id)
        {
            var result = await _bankAccountService.deleteBankAccount(id);
            return Ok(await _reqAndResService.Success(8006, result));
        }
    }
}
