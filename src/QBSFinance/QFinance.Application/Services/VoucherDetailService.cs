using MapsterMapper;
using QFinance.Application.Interfaces;
using QFinance.Application.Middleware;
using QFinance.Domain.DTOs;
using QFinance.Domain.Entities.CoreAccount;
using QFinance.Domain.RequestModels.VoucherDetail;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;

namespace QFinance.Application.Services
{
    public class VoucherDetailService : IVoucherDetailService
    {
        private readonly IVoucherDetailRepository _voucherDetailRepository;
        private readonly IW_VoucherDetailRepository _writeRepository;
        private readonly IVoucherRepository _voucherRepository;
        private readonly IMapper _mapper;

        public VoucherDetailService(
            IVoucherDetailRepository voucherDetailRepository,
            IW_VoucherDetailRepository writeRepository,
            IVoucherRepository voucherRepository,
            IMapper mapper)
        {
            _voucherDetailRepository = voucherDetailRepository;
            _writeRepository = writeRepository;
            _voucherRepository = voucherRepository;
            _mapper = mapper;
        }

        /* =====================================================
            GET ALL
        ===================================================== */

        public async Task<List<VoucherDetailDto>> getAllVoucherDetail()
        {
            var data = await _voucherDetailRepository
                .FindAsync(x => !x.IsDeleted);

            return _mapper.Map<List<VoucherDetailDto>>(data);
        }

        /* =====================================================
            GET BY ID
        ===================================================== */

        public async Task<VoucherDetailDto> getVoucherDetailById(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002); // Invalid Id

            var entity = await _voucherDetailRepository
                .FindFirstOrDefaultAsync(x =>
                    x.Id == id &&
                    !x.IsDeleted);

            if (entity == null)
                throw new BadRequestException(1008); // Not Found

            return _mapper.Map<VoucherDetailDto>(entity);
        }

        /* =====================================================
            ADD
        ===================================================== */

        public async Task<VoucherDetailDto> addVoucherDetail(
            VoucherDetailAddRequestModel model)
        {
            // Voucher must exist
            var voucher = await _voucherRepository
                .FindFirstOrDefaultAsync(x =>
                    x.Id == model.VoucherId &&
                    !x.IsDeleted);

            if (voucher == null)
                throw new BadRequestException(1010); // Voucher Not Found

            // Cannot modify posted voucher
            if (voucher.IsActive)
                throw new BadRequestException(1011); // Voucher Already Posted

            var entity = _mapper.Map<VoucherDetailsEntity>(model);

            entity.CreatedAt = DateTime.UtcNow;
            entity.CreatedBy = "Admin";

            await _writeRepository.CreateAsync(entity);
            await _writeRepository.SaveChangeAsync();

            return _mapper.Map<VoucherDetailDto>(entity);
        }

        /* =====================================================
            UPDATE
        ===================================================== */

        public async Task<VoucherDetailDto> updateVoucherDetail(
            VoucherDetailUpdateRequestModel model)
        {
            var entity = await _voucherDetailRepository
                .FindFirstOrDefaultAsync(x =>
                    x.Id == model.Id &&
                    !x.IsDeleted);

            if (entity == null)
                throw new BadRequestException(1008); // Not Found

            var voucher = await _voucherRepository
                .FindFirstOrDefaultAsync(x => x.Id == entity.VoucherId);

            if (voucher == null)
                throw new BadRequestException(1010); // Voucher Not Found

            if (voucher.IsActive)
                throw new BadRequestException(1011); // Voucher Locked

            _mapper.Map(model, entity);

            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = "Admin";

            _writeRepository.Update(entity);
            await _writeRepository.SaveChangeAsync();

            return _mapper.Map<VoucherDetailDto>(entity);
        }

        /* =====================================================
            DELETE (Soft Delete)
        ===================================================== */

        public async Task<VoucherDetailDto> deleteVoucherDetail(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002); // Invalid Id

            var entity = await _voucherDetailRepository
                .FindFirstOrDefaultAsync(x =>
                    x.Id == id &&
                    !x.IsDeleted);

            if (entity == null)
                throw new BadRequestException(1008); // Not Found

            var voucher = await _voucherRepository
                .FindFirstOrDefaultAsync(x => x.Id == entity.VoucherId);

            if (voucher == null)
                throw new BadRequestException(1010); // Voucher Not Found

            if (voucher.IsActive)
                throw new BadRequestException(1011); // Cannot delete posted voucher

            await _writeRepository.SoftDelete(entity, "Admin");
            await _writeRepository.SaveChangeAsync();

            return _mapper.Map<VoucherDetailDto>(entity);
        }
    }
}