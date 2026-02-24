using QFinance.Domain.CommonModel;
using QFinance.Domain.DTOs;
using QFinance.Domain.Entities;
using QFinance.Domain.Pagination.Wreppers;
using QFinance.Domain.RequestModels.Company;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.Interfaces
{
    public interface ICompanyService
    {
         Task<List<CompanyDto>> getAllCompany();
         Task<PagedResponse<List<CompanyDto>>> getAllComapnyWithPagination(CompaniesWithFilterAndPaginationRequestModel model);
         Task<CompanyDto> getCompanyById(int id);
         Task<CompanyDto> addCompany(CompanyAddRequestModel company);
         Task<CompanyDto> updateCompany(CompanyUpdateRequestModel company);
         Task<CompanyDto> deleteCompany(int id);
    }
}
