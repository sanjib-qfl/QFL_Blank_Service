using Microsoft.AspNetCore.Mvc;
using QFinance.Application.Interfaces;
using QFinance.Domain.Models.CompanyBranch;

namespace QFinance.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyBranchController : ControllerBase
    {
        private readonly ICompanyBranchService _companyBranchService;
        private readonly IReqAndResService _reqAndResService;

        public CompanyBranchController(ICompanyBranchService companyBranchService, IReqAndResService reqAndResService)
        {
            _companyBranchService = companyBranchService;
            _reqAndResService = reqAndResService;
        }

        [HttpPost]
        public async Task<IActionResult> AddCompanyBranch( CompanyBranchAddRequestModel model)
        {
            var result = await _companyBranchService.addCompanyBranch(model);
            return Ok(await _reqAndResService.Success(6001, result));
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCompanyBranch()
        {
            var result = await _companyBranchService.getAllCompanyBranch();
            return Ok(await _reqAndResService.Success(6003, result));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCompanyBranchById(long id)
        {
            var result = await _companyBranchService.getCompanyBranchById(id);
            return Ok(await _reqAndResService.Success(6003, result));
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCompanyBranch(CompanyBranchUpdateRequestModel model)
        {
            var result = await _companyBranchService.updateCompanyBranch(model);
            return Ok(await _reqAndResService.Success(6005, result));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompanyBranch(long id)
        {
            var result = await _companyBranchService.deleteCompanyBranch(id);
            return Ok(await _reqAndResService.Success(6006, result));
        }
    }
}