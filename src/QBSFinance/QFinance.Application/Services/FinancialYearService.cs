using MapsterMapper;
using QFinance.Application.Interfaces;
using QFinance.Application.Middleware;
using QFinance.Domain.DTOs;
using QFinance.Domain.Entities.CoreAccount;
using QFinance.Domain.RequestModels.FinancialYear;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;

namespace QFinance.Application.Services
{
    public class FinancialYearService : IFinancialYearService
    {
        private readonly IFinancialYearRepository _financialYearRepository;
        private readonly IW_FinancialYearRepository _w_FinancialYearRepository;
        private readonly IMapper _mapper;

        public FinancialYearService(IFinancialYearRepository financialYearRepository,IMapper mapper,IW_FinancialYearRepository w_FinancialYearRepository)
        {
            _financialYearRepository = financialYearRepository;
            _w_FinancialYearRepository = w_FinancialYearRepository;
            _mapper = mapper;
        }

        /* =====================================================
            GET ALL
        ===================================================== */

        public async Task<List<FinancialYearDto>> getAllFinancialYear()
        {
            var data = await _financialYearRepository
                .FindAsync(x => !x.IsDeleted);

            return _mapper.Map<List<FinancialYearDto>>(data);
        }

        /* =====================================================
            GET BY ID
        ===================================================== */

        public async Task<FinancialYearDto> getFinancialYearById(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _financialYearRepository
                .FindFirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (entity == null)
                throw new BadRequestException(1008);

            return _mapper.Map<FinancialYearDto>(entity);
        }

        /* =====================================================
            ADD
        ===================================================== */

        public async Task<FinancialYearDto> addFinancialYear(FinancialYearAddRequestModel model)
        {
            var duplicate = await _financialYearRepository
                .FindFirstOrDefaultAsync(x =>
                    !x.IsDeleted &&
                    x.FinancialYear == model.FinancialYear &&
                    x.CompanyId == model.CompanyId &&
                    x.BranchId == model.BranchId);

            if (duplicate != null)
                throw new BadRequestException(7004);

            var entity = _mapper.Map<FinancialYearEntity>(model);

            entity.CreatedAt = DateTime.UtcNow;
            entity.CreatedBy = "Admin";

            await _w_FinancialYearRepository.CreateAsync(entity);
            await _w_FinancialYearRepository.SaveChangeAsync();

            return _mapper.Map<FinancialYearDto>(entity);
        }

        /* =====================================================
            UPDATE
        ===================================================== */

        public async Task<FinancialYearDto> updateFinancialYear(FinancialYearUpdateRequestModel model)
        {
            var existingEntity = await _financialYearRepository
                .FindFirstOrDefaultAsync(x =>
                    x.Id == model.Id &&
                    !x.IsDeleted);

            if (existingEntity == null)
                throw new BadRequestException(1008);

            var duplicate = await _financialYearRepository
                .FindFirstOrDefaultAsync(x =>
                    !x.IsDeleted &&
                    x.FinancialYear == model.FinancialYear &&
                    x.CompanyId == model.CompanyId &&
                    x.BranchId == model.BranchId &&
                    x.Id != model.Id);

            if (duplicate != null)
                throw new BadRequestException(7004);

            _mapper.Map(model, existingEntity);

            existingEntity.UpdatedAt = DateTime.UtcNow;
            existingEntity.UpdatedBy = "Admin";

            _w_FinancialYearRepository.Update(existingEntity);
            await _w_FinancialYearRepository.SaveChangeAsync();

            return _mapper.Map<FinancialYearDto>(existingEntity);
        }

        /* =====================================================
            DELETE (Soft Delete)
        ===================================================== */

        public async Task<FinancialYearDto> deleteFinancialYear(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _financialYearRepository
                .FindFirstOrDefaultAsync(x =>
                    x.Id == id);

            if (entity == null)
                throw new BadRequestException(1008);

            await _w_FinancialYearRepository.SoftDelete(entity, "Admin");
            await _w_FinancialYearRepository.SaveChangeAsync();

            return _mapper.Map<FinancialYearDto>(entity);
        }
    }
}