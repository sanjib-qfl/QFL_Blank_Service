using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using QFinance.Application.Interfaces;
using QFinance.Domain.RequestModels.Company;

namespace QFinance.Api.Controllers
{
    [ApiController]
    [Route("api/companies")]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;
        private readonly IReqAndResService _reqAndResService;

        public CompanyController(ICompanyService companyService, IReqAndResService reqAndResService)
        {
            _companyService = companyService;
            _reqAndResService = reqAndResService;
        }

        [HttpPost]
        public async Task<IActionResult> AddCompany(CompanyAddRequestModel model)
        {   var result = await _companyService.addCompany(model);
             return Ok(await _reqAndResService.Success(6001, result));
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCompany()
        {   var result = await _companyService.getAllCompany();
            return Ok(await _reqAndResService.Success(6003, result));
        }

        [HttpPost("GetAllCompanyWithPagination")]
        public async Task<IActionResult> GetAllCompanyWithPagination(CompaniesWithFilterAndPaginationRequestModel reqModel)
        {   var result = await _companyService.getAllComapnyWithPagination(reqModel);
            return Ok(await _reqAndResService.Success(6003, result));
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCompany(CompanyUpdateRequestModel model)
        {
            var result = await _companyService.updateCompany(model);
            return Ok(await _reqAndResService.Success(6005, result));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompany(int id)
        {
            var result = await _companyService.deleteCompany(id);
            return Ok(await _reqAndResService.Success(6006, result));
        }

    }
}