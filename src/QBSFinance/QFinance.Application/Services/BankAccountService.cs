using MapsterMapper;
using QFinance.Application.Interfaces;
using QFinance.Application.Middleware;
using QFinance.Domain.DTOs;
using QFinance.Domain.Entities;
using QFinance.Domain.Pagination;
using QFinance.Domain.Pagination.Filter;
using QFinance.Domain.Pagination.Helper;
using QFinance.Domain.Pagination.Wreppers;
using QFinance.Domain.RequestModels.BankAccount;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;
using System.Text.Json;

namespace QFinance.Application.Services
{
    public class BankAccountService : IBankAccountService
    {
        private readonly IBankAccountRepository _bankAccountRepository;
        private readonly IW_BankAccountRepository _w_BankAccountRepository;
        private readonly IMapper _mapper;

        public BankAccountService(
            IBankAccountRepository bankAccountRepository,
            IMapper mapper,
            IW_BankAccountRepository w_BankAccountRepository)
        {
            _bankAccountRepository = bankAccountRepository;
            _w_BankAccountRepository = w_BankAccountRepository;
            _mapper = mapper;
        }

        // ================================
        // Add
        // ================================
        public async Task<BankAccountDto> addBankAccount(BankAccountAddRequestModel model)
        {
            // Duplicate check
            var duplicate = await _bankAccountRepository
                .FindFirstOrDefaultAsync(x =>
                    !x.IsDeleted &&
                    x.AccountNo == model.AccountNo &&
                    x.CompanyId == model.CompanyId &&
                    x.BranchId == model.BranchId);

            if (duplicate != null)
                throw new BadRequestException(8004); // Account already exists

            var entity = _mapper.Map<BankAccountEntity>(model);

            entity.CreatedAt = DateTime.UtcNow;
            entity.CreatedBy = "Admin";

            await _w_BankAccountRepository.CreateAsync(entity);
            await _w_BankAccountRepository.SaveChangeAsync();

            return _mapper.Map<BankAccountDto>(entity);
        }

        // ================================
        // Get All
        // ================================
        public async Task<List<BankAccountDto>> getAllBankAccount()
        {
            var data = await _bankAccountRepository.FindAsync(x => !x.IsDeleted);
            return _mapper.Map<List<BankAccountDto>>(data);
        }

        // ================================
        // Get By Id
        // ================================
        public async Task<BankAccountDto> getBankAccountById(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _bankAccountRepository
                .FindFirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (entity == null)
                throw new BadRequestException(1008);

            return _mapper.Map<BankAccountDto>(entity);
        }

        // ================================
        // Update
        // ================================
        public async Task<BankAccountDto> updateBankAccount(BankAccountUpdateRequestModel model)
        {
            var existingEntity = await _bankAccountRepository
                .FindFirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

            if (existingEntity == null)
                throw new BadRequestException(1008); // Not found

            var duplicate = await _bankAccountRepository
                .FindFirstOrDefaultAsync(x =>
                    !x.IsDeleted &&
                    x.AccountNo == model.AccountNo &&
                    x.CompanyId == model.CompanyId &&
                    x.BranchId == model.BranchId &&
                    x.Id != model.Id);

            if (duplicate != null)
                throw new BadRequestException(8004); // Duplicate account

            _mapper.Map(model, existingEntity);

            existingEntity.UpdatedAt = DateTime.UtcNow;
            existingEntity.UpdatedBy = "Admin";

            _w_BankAccountRepository.Update(existingEntity);
            await _w_BankAccountRepository.SaveChangeAsync();

            return _mapper.Map<BankAccountDto>(existingEntity);
        }

        // ================================
        // Delete (Soft Delete)
        // ================================
        public async Task<BankAccountDto> deleteBankAccount(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _bankAccountRepository
                .FindFirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (entity == null)
                throw new BadRequestException(1008);

            await _w_BankAccountRepository.SoftDelete(entity, "Admin");
            await _w_BankAccountRepository.SaveChangeAsync();

            return _mapper.Map<BankAccountDto>(entity);
        }

        public async Task<PagedResponse<List<BankAccountDto>>> FilterWithPagination(PaginationFilter reqModel)
        {

            Dictionary<string, string>? filterDict = null;

            if (!string.IsNullOrWhiteSpace(reqModel.Filters))
            {
                filterDict = JsonSerializer.Deserialize<Dictionary<string, string>>(reqModel.Filters);
            }

            var expr = PredicateBuilder.True<BankAccountEntity>();

            // Optional: whitelist allowed filter fields
            var allowedFilters = new[]
            {
                nameof(BankAccountEntity.BankName),
                nameof(BankAccountEntity.BranchName),
                nameof(BankAccountEntity.TypeOfAccount),
                nameof(BankAccountEntity.AccountNo),
                nameof(BankAccountEntity.RoutingNumber),
                nameof(BankAccountEntity.LoanStatus),
                nameof(BankAccountEntity.ContactNumber),
                nameof(BankAccountEntity.CompanyId),
                nameof(BankAccountEntity.BranchId),
                nameof(BankAccountEntity.CurrentBalance),
                nameof(BankAccountEntity.InterestRate),
                nameof(BankAccountEntity.StartDate)
            };

            if (filterDict != null)
            {
                foreach (var filter in filterDict)
                {
                    if (!allowedFilters.Contains(filter.Key))
                        continue;

                    var filterExpr = DynamicExpressionBuilder
                        .BuildEqualsExpression<BankAccountEntity>(filter.Key, filter.Value);

                    expr = expr.And(filterExpr);
                }
            }

            // Total records
            var totalRecords = await _bankAccountRepository.FindAsync(expr);

            // Query data
            var pagedData = await _bankAccountRepository.QueryAll(expr);

            // Sorting
            pagedData = await _bankAccountRepository.ApplySorting(pagedData, reqModel.OrderBy, reqModel.Order);

            // Paging
            pagedData = pagedData
                .Skip((reqModel.PageNumber - 1) * reqModel.PageSize)
                .Take(reqModel.PageSize);

            // Mapping
            var newList = _mapper.Map<List<BankAccountDto>>(pagedData);

            // Response
            var pagedResponse = PaginationHelper.CreatePagedReponse( newList, reqModel, totalRecords.Count, null, null);

            return pagedResponse;

        }
    }
}