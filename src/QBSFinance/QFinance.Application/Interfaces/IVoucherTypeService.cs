using QFinance.Domain.DTOs;
using QFinance.Domain.RequestModels.VoucherType;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.Interfaces
{
    public interface IVoucherTypeService
    {
        Task<List<VoucherTypeDto>> getAllVoucherType();
        Task<VoucherTypeDto> getVoucherTypeById(long id);
        Task<VoucherTypeDto> addVoucherType(VoucherTypeAddRequestModel model);
        Task<VoucherTypeDto> updateVoucherType(VoucherTypeUpdateRequestModel model);
        Task<VoucherTypeDto> deleteVoucherType(long id);
    }
}
