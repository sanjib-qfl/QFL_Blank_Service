using Microsoft.AspNetCore.Mvc;
using QFinance.Application.Interfaces;
using QFinance.Domain.RequestModels.Voucher;

namespace QFinance.Api.Controllers
{
    [Route("api/vouchers")]
    [ApiController]
    public class VoucherController : ControllerBase
    {
        private readonly IVoucherService _voucherService;
        private readonly IReqAndResService _reqAndResService;

        public VoucherController(
            IVoucherService voucherService,
            IReqAndResService reqAndResService)
        {
            _voucherService = voucherService;
            _reqAndResService = reqAndResService;
        }

        // GET: api/vouchers
        [HttpGet]
        public async Task<IActionResult> GetAllVouchers()
        {
            var result = await _voucherService.getAllVoucher();
            return Ok(await _reqAndResService.Success(7401, result));
        }

        // GET: api/vouchers/5
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetVoucherById(long id)
        {
            var result = await _voucherService.getVoucherById(id);
            return Ok(await _reqAndResService.Success(7401, result));
        }

        // POST: api/vouchers
        [HttpPost]
        public async Task<IActionResult> AddVoucher(VoucherAddRequestModel model)
        {
            var result = await _voucherService.addVoucher(model);
            return Ok(await _reqAndResService.Success(7402, result));
        }

        // PUT: api/vouchers
        [HttpPut]
        public async Task<IActionResult> UpdateVoucher(VoucherUpdateRequestModel model)
        {
            var result = await _voucherService.updateVoucher(model);
            return Ok(await _reqAndResService.Success(7405, result));
        }

        // DELETE: api/vouchers/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteVoucher(long id)
        {
            var result = await _voucherService.deleteVoucher(id);
            return Ok(await _reqAndResService.Success(7406, result));
        }
    }
}