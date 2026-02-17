using QFinance.Domain.CommonModel;
using QFinance.Domain.DTOs;
using QFinance.Domain.Entities;
using QFinance.Domain.Models.Company;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.Interfaces
{
    public interface ICompanyService
    {
         Task<List<CompanyDto>> getAllCompany();
         Task<CompanyDto> getCompanyById(int id);
         Task<CompanyDto> addCompany(CompanyAddRequestModel company);
         Task<CompanyDto> updateCompany(CompanyAddRequestModel company);
         Task<CompanyDto> deleteCompany(int id);
    }
}
