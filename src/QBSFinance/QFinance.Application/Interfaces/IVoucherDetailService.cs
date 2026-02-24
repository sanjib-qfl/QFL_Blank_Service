using QFinance.Domain.DTOs;
using QFinance.Domain.RequestModels.VoucherDetail;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.Interfaces
{
    public interface IVoucherDetailService
    {
        Task<List<VoucherDetailDto>> getAllVoucherDetail();
        Task<VoucherDetailDto> getVoucherDetailById(long id);
        Task<VoucherDetailDto> addVoucherDetail(VoucherDetailAddRequestModel model);
        Task<VoucherDetailDto> updateVoucherDetail(VoucherDetailUpdateRequestModel model);
        Task<VoucherDetailDto> deleteVoucherDetail(long id);
    }
}
