using MapsterMapper;
using QFinance.Application.Interfaces;
using QFinance.Application.Middleware;
using QFinance.Domain.DTOs;
using QFinance.Domain.Entities.CoreAccount;
using QFinance.Domain.RequestModels.FinancialYear;
using QFinance.Domain.RequestModels.FinancialYearDetail;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;

namespace QFinance.Application.Services
{
    public class FinancialYearDetailService : IFinancialYearDetailService
    {
        private readonly IFinancialYearDetailRepository _financialYearDetailRepository;
        private readonly IW_FinancialYearDetailRepository _w_FinancialYearDetailRepository;
        private readonly IMapper _mapper;

        public FinancialYearDetailService(IFinancialYearDetailRepository financialYearDetailRepository,IMapper mapper,IW_FinancialYearDetailRepository w_FinancialYearDetailRepository)
        {
            _financialYearDetailRepository = financialYearDetailRepository;
            _w_FinancialYearDetailRepository = w_FinancialYearDetailRepository;
            _mapper = mapper;
        }

        /* =====================================================
            GET ALL
        ===================================================== */

        public async Task<List<FinancialYearDetailDto>> getAllFinancialYearDetail()
        {
            var data = await _financialYearDetailRepository
                .FindAsync(x => !x.IsDeleted);

            return _mapper.Map<List<FinancialYearDetailDto>>(data);
        }

        /* =====================================================
            GET BY ID
        ===================================================== */

        public async Task<FinancialYearDetailDto> getFinancialYearDetailById(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _financialYearDetailRepository
                .FindFirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (entity == null)
                throw new BadRequestException(1008);

            return _mapper.Map<FinancialYearDetailDto>(entity);
        }

        /* =====================================================
            ADD
        ===================================================== */

        public async Task<FinancialYearDetailDto> addFinancialYearDetail(FinancialYearDetailAddRequestModel model)
        {
            // Validate parent FinancialYear exists
            var duplicate = await _financialYearDetailRepository
                .FindFirstOrDefaultAsync(x =>
                    !x.IsDeleted &&
                    x.FinancialYearId == model.FinancialYearId &&
                    x.SerialNumber == model.SerialNumber);

            if (duplicate != null)
                throw new BadRequestException(7004);

            var entity = _mapper.Map<FinancialYearDetailEntity>(model);

            entity.CreatedAt = DateTime.UtcNow;
            entity.CreatedBy = "Admin";

            await _w_FinancialYearDetailRepository.CreateAsync(entity);
            await _w_FinancialYearDetailRepository.SaveChangeAsync();

            return _mapper.Map<FinancialYearDetailDto>(entity);
        }

        /* =====================================================
            UPDATE
        ===================================================== */

        public async Task<FinancialYearDetailDto> updateFinancialYearDetail(FinancialYearDetailUpdateRequestModel model)
        {
            var existingEntity = await _financialYearDetailRepository
                .FindFirstOrDefaultAsync(x =>
                    x.Id == model.Id &&
                    !x.IsDeleted);

            if (existingEntity == null)
                throw new BadRequestException(1008);

            var duplicate = await _financialYearDetailRepository
                .FindFirstOrDefaultAsync(x =>
                    !x.IsDeleted &&
                    x.FinancialYearId == model.FinancialYearId &&
                    x.SerialNumber == model.SerialNumber &&
                    x.Id != model.Id);

            if (duplicate != null)
                throw new BadRequestException(7004);

            _mapper.Map(model, existingEntity);

            existingEntity.UpdatedAt = DateTime.UtcNow;
            existingEntity.UpdatedBy = "Admin";

            _w_FinancialYearDetailRepository.Update(existingEntity);
            await _w_FinancialYearDetailRepository.SaveChangeAsync();

            return _mapper.Map<FinancialYearDetailDto>(existingEntity);
        }

        /* =====================================================
            DELETE (Soft Delete)
        ===================================================== */

        public async Task<FinancialYearDetailDto> deleteFinancialYearDetail(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _financialYearDetailRepository
                .FindFirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new BadRequestException(1008);

            await _w_FinancialYearDetailRepository
                .SoftDelete(entity, "Admin");

            await _w_FinancialYearDetailRepository
                .SaveChangeAsync();

            return _mapper.Map<FinancialYearDetailDto>(entity);
        }
    }
}