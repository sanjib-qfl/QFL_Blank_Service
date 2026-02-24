using QFinance.Domain.DTOs;
using QFinance.Domain.RequestModels.Bank;
using QFinance.Domain.RequestModels.Batch;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.Interfaces
{
    public interface IBatchService
    {
        Task<List<BatchDto>> getAllBatch();
        Task<BatchDto> getBatchById(long id);
        Task<BatchDto> addBatch(BatchAddRequestModel model);
        Task<BatchDto> updateBatch(BatchUpdateRequestModel model);
        Task<BatchDto> deleteBatch(long id);
    }
}
