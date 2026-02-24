using QFinance.Domain.DTOs;
using QFinance.Domain.Models.CompanyBranch;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.Interfaces
{
    public interface ICompanyBranchService
    {
        Task<List<CompanyBranchDto>> getAllCompanyBranch();
        Task<CompanyBranchDto> getCompanyBranchById(long id);
        Task<CompanyBranchDto> addCompanyBranch(CompanyBranchAddRequestModel companyBranch);
        Task<CompanyBranchDto> updateCompanyBranch(CompanyBranchUpdateRequestModel companyBranch);
        Task<CompanyBranchDto> deleteCompanyBranch(long id);
    }
}
