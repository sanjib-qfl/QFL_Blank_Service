using Microsoft.AspNetCore.Mvc;
using QFinance.Application.Interfaces;
using QFinance.Domain.RequestModels.VoucherDetail;

namespace QFinance.Api.Controllers
{
    [Route("api/voucher-details")]
    [ApiController]
    public class VoucherDetailController : ControllerBase
    {
        private readonly IVoucherDetailService _voucherDetailService;
        private readonly IReqAndResService _reqAndResService;

        public VoucherDetailController(
            IVoucherDetailService voucherDetailService,
            IReqAndResService reqAndResService)
        {
            _voucherDetailService = voucherDetailService;
            _reqAndResService = reqAndResService;
        }

        // GET: api/voucher-details
        [HttpGet]
        public async Task<IActionResult> GetAllVoucherDetails()
        {
            var result = await _voucherDetailService.getAllVoucherDetail();
            return Ok(await _reqAndResService.Success(7501, result));
        }

        // GET: api/voucher-details/5
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetVoucherDetailById(long id)
        {
            var result = await _voucherDetailService.getVoucherDetailById(id);
            return Ok(await _reqAndResService.Success(7501, result));
        }

        // POST: api/voucher-details
        [HttpPost]
        public async Task<IActionResult> AddVoucherDetail(VoucherDetailAddRequestModel model)
        {
            var result = await _voucherDetailService.addVoucherDetail(model);
            return Ok(await _reqAndResService.Success(7502, result));
        }

        // PUT: api/voucher-details
        [HttpPut]
        public async Task<IActionResult> UpdateVoucherDetail(VoucherDetailUpdateRequestModel model)
        {
            var result = await _voucherDetailService.updateVoucherDetail(model);
            return Ok(await _reqAndResService.Success(7505, result));
        }

        // DELETE: api/voucher-details/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteVoucherDetail(long id)
        {
            var result = await _voucherDetailService.deleteVoucherDetail(id);
            return Ok(await _reqAndResService.Success(7506, result));
        }
    }
}