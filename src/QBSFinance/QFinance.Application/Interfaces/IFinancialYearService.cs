using QFinance.Domain.DTOs;
using QFinance.Domain.RequestModels.FinancialYear;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.Interfaces
{
    public interface IFinancialYearService
    {
        Task<List<FinancialYearDto>> getAllFinancialYear();
        Task<FinancialYearDto> getFinancialYearById(long id);
        Task<FinancialYearDto> addFinancialYear(FinancialYearAddRequestModel model);
        Task<FinancialYearDto> updateFinancialYear(FinancialYearUpdateRequestModel model);
        Task<FinancialYearDto> deleteFinancialYear(long id);
    }
}
