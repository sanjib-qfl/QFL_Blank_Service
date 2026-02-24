using QFinance.Domain.DTOs.ChartOfAccount;
using QFinance.Domain.DTOs.ChartOfAccountType;
using QFinance.Domain.RequestModels.ChartOfAccountType;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.Interfaces
{
    public interface ICoaTypeService
    {
        Task<List<CoaTypeDto>> getAllCoaType();
        Task<CoaTypeDto> getCoaTypeById(long id);
        Task<CoaTypeDto> addCoaType(CoaTypeAddRequestModel model);
        Task<CoaTypeDto> updateCoaType(CoaTypeUpdateRequestModel model);
        Task<CoaTypeDto> deleteCoaType(long id);
    }
}
