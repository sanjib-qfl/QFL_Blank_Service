using QFinance.Domain.DTOs;
using QFinance.Domain.RequestModels.FinancialYearDetail;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.Interfaces
{
    public interface IFinancialYearDetailService
    {
        Task<List<FinancialYearDetailDto>> getAllFinancialYearDetail();
        Task<FinancialYearDetailDto> getFinancialYearDetailById(long id);
        Task<FinancialYearDetailDto> addFinancialYearDetail(FinancialYearDetailAddRequestModel model);
        Task<FinancialYearDetailDto> updateFinancialYearDetail(FinancialYearDetailUpdateRequestModel model);
        Task<FinancialYearDetailDto> deleteFinancialYearDetail(long id);
    }
}
