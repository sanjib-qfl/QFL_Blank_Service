using Microsoft.AspNetCore.Mvc;
using QFinance.Application.Interfaces;
using QFinance.Application.Services;
using QFinance.Domain.RequestModels.Bank;
using QFinance.Domain.RequestModels.Batch;

namespace QFinance.Api.Controllers
{
    [Route("api/batches")]
    [ApiController]
    public class BatchController : ControllerBase
    {
        private readonly IBatchService _batchService;
        private readonly IReqAndResService _reqAndResService;
        public BatchController(IBatchService batchService, IReqAndResService reqAndResService)
        {
            _batchService = batchService;
            _reqAndResService = reqAndResService;
        }

        // GET: api/batches
        [HttpGet]
        public async Task<IActionResult> GetAllBatches()
        {
            var result = await _batchService.getAllBatch();
            return Ok(await _reqAndResService.Success(7001, result));
        }

        // GET: api/batches/5
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetBatchById(long id)
        {
            var result = await _batchService.getBatchById(id);
            return Ok(await _reqAndResService.Success(7001, result));
        }

        // POST: api/batches
        [HttpPost]
        public async Task<IActionResult> AddBatch([FromBody] BatchAddRequestModel model)
        {
            var result = await _batchService.addBatch(model);
            return Ok(await _reqAndResService.Success(7001, result));
        }

        // PUT: api/batches/5
        [HttpPut]
        public async Task<IActionResult> UpdateBatch(BatchUpdateRequestModel model)
        {
            var result = await _batchService.updateBatch(model);
            return Ok(await _reqAndResService.Success(7005, result));
        }

        // DELETE: api/banks/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteBatch(long id)
        {
            var result = await _batchService.deleteBatch(id);
            return Ok(await _reqAndResService.Success(7006, result));
        }
    }
}
