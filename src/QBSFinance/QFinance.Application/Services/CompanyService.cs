using MapsterMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using QFinance.Api.Middleware;
using QFinance.Api.Models.Company;
using QFinance.Application.Interfaces;
using QFinance.Domain.CommonModel;
using QFinance.Domain.DTOs;
using QFinance.Domain.Entities;
using QFinance.Infrastructure.IRepositories;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace QFinance.Application.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IMapper _mapper;


        public CompanyService(ICompanyRepository companyRepository, IMapper mapper)
        {
            _companyRepository = companyRepository;
            _mapper = mapper;
        }

        public async Task<CompanyDto> addCompany(CompanyAddRequestModel company)
        {

            var getData = await _companyRepository.FindFirstOrDefaultAsync(x => x.SortName == company.SortName);
            if(getData != null)
            {
                throw new BadRequestException(6004);
            }

            var entity = _mapper.Map<CompanyEntity>(company);
            entity.CreatedAt = DateTime.UtcNow;
            entity.CreatedBy = "Admin"; // Replace with actual user info
            await _companyRepository.CreateAsync(entity);
            if (await _companyRepository.SaveChangeAsync() < 0)
            {
                throw new BadRequestException(1009);
            }
            var result = _mapper.Map<CompanyDto>(entity);
            return result;
        }

        public async Task<CompanyDto> deleteCompany(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<CompanyDto>> getAllCompany()
        {
            try
            {
                var getall = await _companyRepository.FindAsync(null);
                var newCompanyList = _mapper.Map<List<CompanyDto>>(getall);
                return newCompanyList;
            }
            catch (Exception ex)
            {
                throw new InternalServerException(5001);
            }
        }

        public async Task<CompanyDto> getCompanyById(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<CompanyDto> updateCompany(CompanyAddRequestModel company)
        {
            throw new NotImplementedException();
        }
    }
}
