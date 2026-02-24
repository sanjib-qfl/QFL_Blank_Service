using MapsterMapper;
using QFinance.Application.Interfaces;
using QFinance.Application.Middleware;
using QFinance.Domain.DTOs;
using QFinance.Domain.Entities.CoreAccount;
using QFinance.Domain.RequestModels.VoucherType;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;

namespace QFinance.Application.Services
{
    public class VoucherTypeService : IVoucherTypeService
    {
        private readonly IVoucherTypeRepository _voucherTypeRepository;
        private readonly IW_VoucherTypeRepository _w_VoucherTypeRepository;
        private readonly IMapper _mapper;

        public VoucherTypeService(
            IVoucherTypeRepository voucherTypeRepository,
            IW_VoucherTypeRepository w_VoucherTypeRepository,
            IMapper mapper)
        {
            _voucherTypeRepository = voucherTypeRepository;
            _w_VoucherTypeRepository = w_VoucherTypeRepository;
            _mapper = mapper;
        }

        /* =====================================================
            GET ALL
        ===================================================== */

        public async Task<List<VoucherTypeDto>> getAllVoucherType()
        {
            var data = await _voucherTypeRepository
                .FindAsync(x => !x.IsDeleted);

            return _mapper.Map<List<VoucherTypeDto>>(data);
        }

        /* =====================================================
            GET BY ID
        ===================================================== */

        public async Task<VoucherTypeDto> getVoucherTypeById(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _voucherTypeRepository
                .FindFirstOrDefaultAsync(x =>
                    x.Id == id &&
                    !x.IsDeleted);

            if (entity == null)
                throw new BadRequestException(1008);

            return _mapper.Map<VoucherTypeDto>(entity);
        }

        /* =====================================================
            ADD
        ===================================================== */

        public async Task<VoucherTypeDto> addVoucherType(VoucherTypeAddRequestModel model)
        {
            var duplicate = await _voucherTypeRepository
                .FindFirstOrDefaultAsync(x =>
                    !x.IsDeleted &&
                    x.Code == model.Code &&
                    x.CompanyId == model.CompanyId &&
                    x.BranchId == model.BranchId);

            if (duplicate != null)
                throw new BadRequestException(8004); // Voucher Type Code already exists

            var entity = _mapper.Map<VoucherTypeEntity>(model);

            entity.CreatedAt = DateTime.UtcNow;
            entity.CreatedBy = "Admin";

            await _w_VoucherTypeRepository.CreateAsync(entity);
            await _w_VoucherTypeRepository.SaveChangeAsync();

            return _mapper.Map<VoucherTypeDto>(entity);
        }

        /* =====================================================
            UPDATE
        ===================================================== */

        public async Task<VoucherTypeDto> updateVoucherType(VoucherTypeUpdateRequestModel model)
        {
            var existingEntity = await _voucherTypeRepository
                .FindFirstOrDefaultAsync(x =>
                    x.Id == model.Id &&
                    !x.IsDeleted);

            if (existingEntity == null)
                throw new BadRequestException(1008);

            var duplicate = await _voucherTypeRepository
                .FindFirstOrDefaultAsync(x =>
                    !x.IsDeleted &&
                    x.Code == model.Code &&
                    x.CompanyId == model.CompanyId &&
                    x.BranchId == model.BranchId &&
                    x.Id != model.Id);

            if (duplicate != null)
                throw new BadRequestException(8004);

            _mapper.Map(model, existingEntity);

            existingEntity.UpdatedAt = DateTime.UtcNow;
            existingEntity.UpdatedBy = "Admin";

            _w_VoucherTypeRepository.Update(existingEntity);
            await _w_VoucherTypeRepository.SaveChangeAsync();

            return _mapper.Map<VoucherTypeDto>(existingEntity);
        }

        /* =====================================================
            DELETE (Soft Delete)
        ===================================================== */

        public async Task<VoucherTypeDto> deleteVoucherType(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _voucherTypeRepository
                .FindFirstOrDefaultAsync(x =>
                    x.Id == id);

            if (entity == null)
                throw new BadRequestException(1008);

            await _w_VoucherTypeRepository.SoftDelete(entity, "Admin");
            await _w_VoucherTypeRepository.SaveChangeAsync();

            return _mapper.Map<VoucherTypeDto>(entity);
        }
    }
}