using QFinance.Domain.DTOs;
using QFinance.Domain.RequestModels.Voucher;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.Interfaces
{
    public interface IVoucherService
    {
        Task<List<VoucherDto>> getAllVoucher();
        Task<VoucherDto> getVoucherById(long id);
        Task<VoucherDto> addVoucher(VoucherAddRequestModel model);
        Task<VoucherDto> updateVoucher(VoucherUpdateRequestModel model);
        Task<VoucherDto> deleteVoucher(long id);
    }
}
