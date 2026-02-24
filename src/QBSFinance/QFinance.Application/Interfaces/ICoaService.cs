using QFinance.Domain.DTOs.ChartOfAccount;
using QFinance.Domain.RequestModels.ChartOfAccount;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.Interfaces
{
    public interface ICoaService
    {
        Task<List<CoaDto>> getAllCoa();
        Task<CoaDto> getCoaById(long id);
        Task<CoaDto> addCoa(CoaAddRequestModel model);
        Task<CoaDto> updateCoa(CoaUpdateRequestModel model);
        Task<CoaDto> deleteCoa(long id);
    }
}
