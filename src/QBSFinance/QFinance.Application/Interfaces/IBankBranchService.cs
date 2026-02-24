using QFinance.Domain.DTOs;
using QFinance.Domain.Pagination.Filter;
using QFinance.Domain.Pagination.Wreppers;
using QFinance.Domain.RequestModels.BankBranch;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.Interfaces
{
    public interface IBankBranchService
    {
        Task<List<BankBranchDto>> getAllBankBranch();
        Task<BankBranchDto> getBankBranchById(long id);
        Task<BankBranchDto> addBankBranch(BankBranchAddRequestModel model);
        Task<BankBranchDto> updateBankBranch(BankBranchUpdateRequestModel model);
        Task<BankBranchDto> deleteBankBranch(long id);

        Task<PagedResponse<List<BankBranchDto>>> FilterWithPagination(PaginationFilter reqModel);
    }
}
