using MapsterMapper;
using QFinance.Application.Interfaces;
using QFinance.Application.Middleware;
using QFinance.Domain.DTOs;
using QFinance.Domain.Entities;
using QFinance.Domain.Pagination;
using QFinance.Domain.Pagination.Filter;
using QFinance.Domain.Pagination.Helper;
using QFinance.Domain.Pagination.Wreppers;
using QFinance.Domain.RequestModels.Bank;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;
using System.Text.Json;

namespace QFinance.Application.Services
{
    public class BankService : IBankService
    {
        private readonly IBankRepository _bankRepository;
        private readonly IW_BankRepository _w_BankRepository;
        private readonly IMapper _mapper;

        public BankService(IBankRepository bankRepository, IMapper mapper,IW_BankRepository w_BankRepository)
        {
            _bankRepository = bankRepository;
            _w_BankRepository = w_BankRepository;
            _mapper = mapper;
        }

        public async Task<List<BankDto>> getAllBank()
        {
            var data = await _bankRepository.FindAsync(null);
            return _mapper.Map<List<BankDto>>(data);
        }

        public async Task<BankDto> getBankById(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _bankRepository
                .FindFirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new BadRequestException(1008);

            return _mapper.Map<BankDto>(entity);
        }

        public async Task<BankDto> addBank(BankAddRequestModel model)
        {
            var duplicate = await _bankRepository
            .FindFirstOrDefaultAsync(x =>
            !x.IsDeleted &&
            (x.BankName == model.BankName ||
             x.BankCode == model.BankCode) &&
            x.CompanyId == model.CompanyId &&
            x.BranchId == model.BranchId);

            if (duplicate != null)
                throw new BadRequestException(7004);

            var entity = _mapper.Map<BankEntity>(model);

            entity.CreatedAt = DateTime.UtcNow;
            entity.CreatedBy = "Admin";

            await _w_BankRepository.CreateAsync(entity);
            await _w_BankRepository.SaveChangeAsync();

            return _mapper.Map<BankDto>(entity);
        }

        public async Task<BankDto> updateBank(BankUpdateRequestModel model)
        {
            // FluentValidation already validates:
            // - Id > 0
            // - BankName not empty
            // - BankCode not empty
            // - CompanyId valid
            // - BranchId valid

            var existingEntity = await _bankRepository
                .FindFirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

            if (existingEntity == null)
                throw new BadRequestException(1008);

            var duplicate = await _bankRepository
                .FindFirstOrDefaultAsync(x =>
                    !x.IsDeleted &&
                    (x.BankName == model.BankName ||
                     x.BankCode == model.BankCode) &&
                    x.CompanyId == model.CompanyId &&
                    x.BranchId == model.BranchId &&
                    x.Id != model.Id);

            if (duplicate != null)
                throw new BadRequestException(7004);

            // Map updated fields
            _mapper.Map(model, existingEntity);

            existingEntity.UpdatedAt = DateTime.UtcNow;
            existingEntity.UpdatedBy = "Admin";

            _w_BankRepository.Update(existingEntity);
            await _w_BankRepository.SaveChangeAsync();

            return _mapper.Map<BankDto>(existingEntity);
        }

        public async Task<BankDto> deleteBank(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _bankRepository
                .FindFirstOrDefaultAsync(x =>
                    x.Id == id);

            if (entity == null)
                throw new BadRequestException(1008);

            await _w_BankRepository.SoftDelete(entity, "Admin");
            await _w_BankRepository.SaveChangeAsync();

            return _mapper.Map<BankDto>(entity);
        }

        public async Task<PagedResponse<List<BankDto>>> FilterWithPagination(PaginationFilter reqModel)
        {

            Dictionary<string, string>? filterDict = null;

            if (!string.IsNullOrWhiteSpace(reqModel.Filters))
            {
                filterDict = JsonSerializer.Deserialize<Dictionary<string, string>>(reqModel.Filters);
            }

            var expr = PredicateBuilder.True<BankEntity>();

            // Optional: whitelist allowed filter fields
            var allowedFilters = new[]
            {
                nameof(BankEntity.BankName).ToLower(),
                nameof(BankEntity.BankCode).ToLower(),
                nameof(BankEntity.CompanyId).ToLower(),
                nameof(BankEntity.BranchId).ToLower(),
            };

            if (filterDict != null)
            {
                foreach (var filter in filterDict)
                {
                    if (!allowedFilters.Contains(filter.Key.ToLower()))
                        continue;

                    //var filterExpr = DynamicExpressionBuilder
                    //    .BuildEqualsExpression<BankEntity>(filter.Key, filter.Value);

                    var filterExpr = DynamicExpressionBuilder
                        .BuildSqlLikeExpression<BankEntity>(filter.Key, filter.Value);

                    expr = expr.And(filterExpr);
                }
            }

            // Total records
            var totalRecords = await _bankRepository.FindAsync(expr);

            // Query data
            var pagedData = await _bankRepository.QueryAll(expr);

            // Sorting
            pagedData = await _bankRepository.ApplySorting(pagedData, reqModel.OrderBy, reqModel.Order);

            // Paging
            pagedData = pagedData
                .Skip((reqModel.PageNumber - 1) * reqModel.PageSize)
                .Take(reqModel.PageSize);

            // Mapping
            var newList = _mapper.Map<List<BankDto>>(pagedData);

            // Response
            var pagedResponse = PaginationHelper.CreatePagedReponse(newList, reqModel, totalRecords.Count, null, null);

            return pagedResponse;

        }
    }
}