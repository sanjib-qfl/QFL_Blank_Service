using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QFinance.Application.Interfaces;
using QFinance.Application.Services;
using QFinance.Domain.Pagination.Filter;
using QFinance.Domain.RequestModels.BankBranch;

namespace QFinance.Api.Controllers
{
    [Route("api/bank-branches")]
    [ApiController]
    public class BankBranchController : ControllerBase
    {
        private readonly IBankBranchService _bankBranchService;
        private readonly IReqAndResService _reqAndResService;

        public BankBranchController(IReqAndResService reqAndResService, IBankBranchService bankBranchService)
        {
            _reqAndResService = reqAndResService;
            _bankBranchService = bankBranchService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBankBranch()
        {
            var result = await _bankBranchService.getAllBankBranch();
            return Ok(await _reqAndResService.Success(8001, result));
        }
        // GET: api/banks/5
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetBankBranchById(long id)
        {
            var result = await _bankBranchService.getBankBranchById(id);
            return Ok(await _reqAndResService.Success(8001, result));
        }

        // POST: api/banks
        [HttpPost]
        public async Task<IActionResult> AddBankBranch([FromBody] BankBranchAddRequestModel model)
        {
            var result = await _bankBranchService.addBankBranch(model);
            return Ok(await _reqAndResService.Success(8001, result));
        }

        // PUT: api/banks/5
        [HttpPut]
        public async Task<IActionResult> UpdateBankBranch(BankBranchUpdateRequestModel model)
        {
            var result = await _bankBranchService.updateBankBranch(model);
            return Ok(await _reqAndResService.Success(8005, result));
        }

        // DELETE: api/banks/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteBankBranch(long id)
        {
            var result = await _bankBranchService.deleteBankBranch(id);
            return Ok(await _reqAndResService.Success(8006, result));
        }

        [HttpGet("filter-with-pagination")]
        public async Task<IActionResult> GetAllCompanyWithPagination([FromQuery] PaginationFilter reqModel)
        {
            var result = await _bankBranchService.FilterWithPagination(reqModel);
            return Ok(await _reqAndResService.Success(6003, result));
        }
    }
}
