using Microsoft.AspNetCore.Mvc;
using QFinance.Application.Interfaces;
using QFinance.Domain.RequestModels.VoucherType;

namespace QFinance.Api.Controllers
{
    [Route("api/voucher-types")]
    [ApiController]
    public class VoucherTypeController : ControllerBase
    {
        private readonly IVoucherTypeService _voucherTypeService;
        private readonly IReqAndResService _reqAndResService;

        public VoucherTypeController(
            IVoucherTypeService voucherTypeService,
            IReqAndResService reqAndResService)
        {
            _voucherTypeService = voucherTypeService;
            _reqAndResService = reqAndResService;
        }

        // GET: api/voucher-types
        [HttpGet]
        public async Task<IActionResult> GetAllVoucherTypes()
        {
            var result = await _voucherTypeService.getAllVoucherType();
            return Ok(await _reqAndResService.Success(7301, result));
        }

        // GET: api/voucher-types/5
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetVoucherTypeById(long id)
        {
            var result = await _voucherTypeService.getVoucherTypeById(id);
            return Ok(await _reqAndResService.Success(7301, result));
        }

        // POST: api/voucher-types
        [HttpPost]
        public async Task<IActionResult> AddVoucherType(VoucherTypeAddRequestModel model)
        {
            var result = await _voucherTypeService.addVoucherType(model);
            return Ok(await _reqAndResService.Success(7302, result));
        }

        // PUT: api/voucher-types
        [HttpPut]
        public async Task<IActionResult> UpdateVoucherType(VoucherTypeUpdateRequestModel model)
        {
            var result = await _voucherTypeService.updateVoucherType(model);
            return Ok(await _reqAndResService.Success(7305, result));
        }

        // DELETE: api/voucher-types/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteVoucherType(long id)
        {
            var result = await _voucherTypeService.deleteVoucherType(id);
            return Ok(await _reqAndResService.Success(7306, result));
        }
    }
}