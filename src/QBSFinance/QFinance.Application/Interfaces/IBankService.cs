using QFinance.Domain.DTOs;
using QFinance.Domain.Pagination.Filter;
using QFinance.Domain.Pagination.Wreppers;
using QFinance.Domain.RequestModels.Bank;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.Interfaces
{
    public interface IBankService
    {
        Task<List<BankDto>> getAllBank();
        Task<BankDto> getBankById(long id);
        Task<BankDto> addBank(BankAddRequestModel model);
        Task<BankDto> updateBank(BankUpdateRequestModel model);
        Task<BankDto> deleteBank(long id);
        Task<PagedResponse<List<BankDto>>> FilterWithPagination(PaginationFilter reqModel);
    }
}
