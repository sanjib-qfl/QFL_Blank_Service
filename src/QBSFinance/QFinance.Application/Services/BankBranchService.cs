using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using QFinance.Application.Interfaces;
using QFinance.Application.Middleware;
using QFinance.Domain.DTOs;
using QFinance.Domain.Entities;
using QFinance.Domain.Pagination;
using QFinance.Domain.Pagination.Filter;
using QFinance.Domain.Pagination.Helper;
using QFinance.Domain.Pagination.Wreppers;
using QFinance.Domain.RequestModels.BankBranch;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace QFinance.Application.Services
{
    public class BankBranchService : IBankBranchService
    {
        private readonly IBankBranchRepository _bankBranchRepository;
        private readonly IW_BankBranchRepository _w_BankBranchRepository;
        private readonly IMapper _mapper;
        public BankBranchService(IBankBranchRepository bankBranchRepository, IMapper mapper,IW_BankBranchRepository w_BankBranchRepository)
        {
            _bankBranchRepository = bankBranchRepository;
            _w_BankBranchRepository = w_BankBranchRepository;
            _mapper = mapper;
        }
        public async Task<BankBranchDto> addBankBranch(BankBranchAddRequestModel model)
        {
            // Duplicate check
            var duplicate = await _bankBranchRepository
                .FindFirstOrDefaultAsync(x =>
                    !x.IsDeleted &&
                    x.BankBranchName == model.BankBranchName &&
                    x.BankId == model.BankId &&
                    x.CompanyId == model.CompanyId &&
                    x.BranchId == model.BranchId);

            if (duplicate != null)
                throw new BadRequestException(7004);

            var entity = _mapper.Map<BankBranchEntity>(model);

            entity.CreatedAt = DateTime.UtcNow;
            entity.CreatedBy = "Admin";

            await _w_BankBranchRepository.CreateAsync(entity);
            await _w_BankBranchRepository.SaveChangeAsync();

            return _mapper.Map<BankBranchDto>(entity);
        }

        public async Task<BankBranchDto> deleteBankBranch(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _bankBranchRepository
                .FindFirstOrDefaultAsync(x =>
                    x.Id == id);

            if (entity == null)
                throw new BadRequestException(1008);

            await _w_BankBranchRepository.SoftDelete(entity, "Admin");
            await _w_BankBranchRepository.SaveChangeAsync();

            return _mapper.Map<BankBranchDto>(entity);
        }

        public async Task<List<BankBranchDto>> getAllBankBranch()
        {
            //var data = await _bankBranchRepository.GetAllWithBankAsync();

            //var branchesWithBank = data.Select(x => new BankBranchDto
            //{
            //    Id = x.Id,
            //    BankBranchName = x.BankBranchName,
            //    BankId = x.BankId,
            //    CompanyId = x.CompanyId,
            //    BranchId = x.BranchId,
            //    BankName = x.Bank?.BankName
            //}).ToList();

            //return branchesWithBank;

            return null;
        }

        public async Task<BankBranchDto> getBankBranchById(long id)
        {
            //if (id <= 0)
            //    throw new BadRequestException(1002);

            //var entity = await _bankBranchRepository
            //    .FindFirstOrDefaultAsync(x => x.Id == id);

            //if (entity == null)
            //    throw new BadRequestException(1008);

            //var branchWithBank = new BankBranchDto
            //{
            //    Id = entity.Id,
            //    BankBranchName = entity.BankBranchName,
            //    BankId = entity.BankId,
            //    CompanyId = entity.CompanyId,
            //    BranchId = entity.BranchId,
            //    BankName = entity.Bank?.BankName
            //};

            //return branchWithBank;
            return null;
        }

        public async Task<BankBranchDto> updateBankBranch(BankBranchUpdateRequestModel model)
        {
            var existingEntity = await _bankBranchRepository
            .FindFirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

            if (existingEntity == null)
                throw new BadRequestException(1008);

            // Duplicate check (exclude current record)
            var duplicate = await _bankBranchRepository
                .FindFirstOrDefaultAsync(x =>
                    !x.IsDeleted &&
                    x.BankBranchName == model.BankBranchName &&
                    x.BankId == model.BankId &&
                    x.CompanyId == model.CompanyId &&
                    x.BranchId == model.BranchId &&
                    x.Id != model.Id);

            if (duplicate != null)
                throw new BadRequestException(7004);

            // Update using Mapster
            _mapper.Map(model, existingEntity);

            existingEntity.UpdatedAt = DateTime.UtcNow;
            existingEntity.UpdatedBy = "Admin";

            _w_BankBranchRepository.Update(existingEntity);
            await _w_BankBranchRepository.SaveChangeAsync();

            return _mapper.Map<BankBranchDto>(existingEntity);
        }

        public async Task<PagedResponse<List<BankBranchDto>>> FilterWithPagination(PaginationFilter reqModel)
        {

            Dictionary<string, string>? filterDict = null;

            if (!string.IsNullOrWhiteSpace(reqModel.Filters))
            {
                filterDict = JsonSerializer.Deserialize<Dictionary<string, string>>(reqModel.Filters);
            }

            // Optional: whitelist allowed filter fields
            //var allowedFilters = new[]
            //{
            //    nameof(BankBranchEntity.BankBranchName).ToLower(),
            //    "Bank.BankName".ToLower(),
            //};
            var allowedFilters = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                nameof(BankBranchEntity.BankBranchName),
                "Bank.BankName"
            };
            var expr = PredicateBuilder.True<BankBranchEntity>();
            if (filterDict != null)
            {
                expr = await _bankBranchRepository.GenerateNestedLikeFilter(new BankBranchEntity(), filterDict, allowedFilters);
            }

            // Total records
            var totalRecords = await _bankBranchRepository.FindAsync(expr);
            // Query data
            var pagedData = await _bankBranchRepository.GetAllBranchWithFilterAndPagination(expr);
            // Sorting
            pagedData = await _bankBranchRepository.ApplySorting(pagedData, reqModel.OrderBy, reqModel.Order);
            // Paging
            pagedData = pagedData
                .Skip((reqModel.PageNumber - 1) * reqModel.PageSize)
                .Take(reqModel.PageSize);

            // Response
            var pagedResponse = PaginationHelper.CreatePagedReponse(pagedData.ToList(), reqModel, totalRecords.Count, null, null);

            return pagedResponse;

        }




    }
}
