using QFinance.Domain.DTOs;
using QFinance.Domain.Pagination.Filter;
using QFinance.Domain.Pagination.Wreppers;
using QFinance.Domain.RequestModels.BankAccount;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.Interfaces
{
    public interface IBankAccountService
    {
        Task<List<BankAccountDto>> getAllBankAccount();
        Task<BankAccountDto> getBankAccountById(long id);
        Task<BankAccountDto> addBankAccount(BankAccountAddRequestModel model);
        Task<BankAccountDto> updateBankAccount(BankAccountUpdateRequestModel model);
        Task<BankAccountDto> deleteBankAccount(long id);
        Task<PagedResponse<List<BankAccountDto>>> FilterWithPagination(PaginationFilter reqModel);
    }
}
