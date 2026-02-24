using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using QFinance.Application.Interfaces;
using QFinance.Application.Middleware;
using QFinance.Domain.CommonModel;
using QFinance.Domain.DTOs;
using QFinance.Domain.Entities;
using QFinance.Domain.Pagination;
using QFinance.Domain.Pagination.Helper;
using QFinance.Domain.Pagination.Wreppers;
using QFinance.Domain.RequestModels.Company;
using QFinance.Infrastructure.ReadDB.IRepositories;
using QFinance.Infrastructure.WriteDB.IRepository;
using QFinance.Infrastructure.WriteDB.IRepository;
using System.Reflection;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace QFinance.Application.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IW_CompanyRepository _w_CompanyRepository;
        private readonly IMapper _mapper;
        public CompanyService(ICompanyRepository companyRepository,IW_CompanyRepository w_CompanyRepository,IMapper mapper)
        {
            _companyRepository = companyRepository;
            _w_CompanyRepository = w_CompanyRepository;
            _mapper = mapper;
            _w_CompanyRepository = w_CompanyRepository;
        }

        public async Task<CompanyDto> addCompany(CompanyAddRequestModel model)
        {

            var duplicate = await _companyRepository.FindFirstOrDefaultAsync(x =>
            !x.IsDeleted &&
            x.SortName == model.SortName);

            if (duplicate != null)
                throw new BadRequestException(6004);

            var entity = _mapper.Map<CompanyEntity>(model);

            entity.CreatedAt = DateTime.UtcNow;
            entity.CreatedBy = "Admin"; // Replace with actual user info
            await _w_CompanyRepository.CreateAsync(entity);
            if (await _w_CompanyRepository.SaveChangeAsync() < 0)
            {
                throw new BadRequestException(1009);
            }
            var result = _mapper.Map<CompanyDto>(entity);
            return result;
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

        public async Task<PagedResponse<List<CompanyDto>>> getAllComapnyWithPagination(CompaniesWithFilterAndPaginationRequestModel model)
        {
            var expr = PredicateBuilder.True<CompanyEntity>();
            var original = expr;
            if (!string.IsNullOrEmpty(model.Email))
            {
                expr = expr.And(x => x.Email == model.Email);
            }
            if (!string.IsNullOrEmpty(model.Phone))
            {
                expr = expr.And(x => x.Phone == model.Phone); //model.UserName);
            }
            if (!string.IsNullOrEmpty(model.CompanyName))
            {
                expr = expr.And(x => x.CompanyName.Contains(model.CompanyName));
            }
            if (!string.IsNullOrEmpty(model.SortName))
            {
                expr = expr.And(x => x.SortName == model.SortName);
            }
            if (expr == original)
            {
                expr = x => x.IsActive == true;
            }
            

            //var totalRecords = await _context.Users.Where(x=> x.UserName == model.UserName).CountAsync();
            var totalRecords = await _companyRepository.FindAsync(expr);

            var pagedData = await _companyRepository.QueryAll(expr);
            pagedData = await _companyRepository.ApplySorting(pagedData, model.OrderBy, model.SortBy);
            pagedData = pagedData.Skip((model.PageNumber - 1) * model.PageSize).Take(model.PageSize);

            var newList = _mapper.Map<List<CompanyDto>>(pagedData);
            var pagedRepones = PaginationHelper.CreatePagedReponse(newList, model, totalRecords.Count, null, null);
            return pagedRepones;

        }

        public async Task<CompanyDto> getCompanyById(int id)
        {
            var entity = await _companyRepository.FindFirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (entity == null)
                throw new BadRequestException(6005);

            return _mapper.Map<CompanyDto>(entity);
        }

        public async Task<CompanyDto> updateCompany(CompanyUpdateRequestModel model)
        {
            var existingEntity = await _companyRepository.FindFirstOrDefaultAsync(x => x.Id == model.Id);

            if (existingEntity == null)
            {
                throw new BadRequestException(1008);
            }

            // Duplicate SortName check (exclude current)
            var duplicate = await _companyRepository
                .FindFirstOrDefaultAsync(x =>
                    !x.IsDeleted &&
                    x.SortName == model.SortName &&
                    x.Id != model.Id);

            if (duplicate != null)
                throw new BadRequestException(6004);

            _mapper.Map(model, existingEntity);

            existingEntity.UpdatedAt = DateTime.UtcNow;
            existingEntity.UpdatedBy = "Admin"; // Replace with actual logged-in user

            _w_CompanyRepository.Update(existingEntity);

            if (await _w_CompanyRepository.SaveChangeAsync() <= 0)
            {
                throw new BadRequestException(1010);
            }

            return _mapper.Map<CompanyDto>(existingEntity);
        }

        public async Task<CompanyDto> deleteCompany(int id)
        {
            var entity = await _companyRepository
                .FindFirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new BadRequestException(1008); // Not found

            await _w_CompanyRepository.SoftDelete(entity,"Admin");

            if (await _w_CompanyRepository.SaveChangeAsync() <= 0)
                throw new BadRequestException(1011);

            return _mapper.Map<CompanyDto>(entity);
        }
    }
}
