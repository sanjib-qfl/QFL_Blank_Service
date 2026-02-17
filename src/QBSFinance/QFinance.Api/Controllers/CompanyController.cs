using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using QFinance.Application.Interfaces;
using QFinance.Domain.Models.Company;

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
    }
}