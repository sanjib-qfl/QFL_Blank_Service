using MapsterMapper;
using QFinance.Application.Interfaces;
using QFinance.Application.Middleware;
using QFinance.Domain.DTOs;
using QFinance.Domain.Entities.CoreAccount;
using QFinance.Domain.RequestModels.Voucher;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;

namespace QFinance.Application.Services
{
    public class VoucherService : IVoucherService
    {
        private readonly IVoucherRepository _voucherRepository;
        private readonly IW_VoucherRepository _w_VoucherRepository;
        private readonly IMapper _mapper;

        public VoucherService(
            IVoucherRepository voucherRepository,
            IW_VoucherRepository w_VoucherRepository,
            IMapper mapper)
        {
            _voucherRepository = voucherRepository;
            _w_VoucherRepository = w_VoucherRepository;
            _mapper = mapper;
        }

        /* ================================
            GET ALL
        ================================= */

        public async Task<List<VoucherDto>> getAllVoucher()
        {
            var data = await _voucherRepository
                .FindAsync(x => !x.IsDeleted);

            return _mapper.Map<List<VoucherDto>>(data);
        }

        /* ================================
            GET BY ID
        ================================= */

        public async Task<VoucherDto> getVoucherById(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _voucherRepository
                .FindFirstOrDefaultAsync(x =>
                    x.Id == id &&
                    !x.IsDeleted);

            if (entity == null)
                throw new BadRequestException(1008);

            return _mapper.Map<VoucherDto>(entity);
        }

        /* ================================
            ADD
        ================================= */

        public async Task<VoucherDto> addVoucher(VoucherAddRequestModel model)
        {
            if (model.TotalDrAmount != model.TotalCrAmount)
                throw new BadRequestException(9001); // Debit & Credit mismatch

            var duplicate = await _voucherRepository
                .FindFirstOrDefaultAsync(x =>
                    !x.IsDeleted &&
                    x.VoucherNumber == model.VoucherNumber &&
                    x.CompanyId == model.CompanyId &&
                    x.BranchId == model.BranchId);

            if (duplicate != null)
                throw new BadRequestException(9002); // Voucher number exists

            var entity = _mapper.Map<VoucherEntity>(model);

            entity.CreatedAt = DateTime.UtcNow;
            entity.CreatedBy = "Admin";

            await _w_VoucherRepository.CreateAsync(entity);
            await _w_VoucherRepository.SaveChangeAsync();

            return _mapper.Map<VoucherDto>(entity);
        }

        /* ================================
            UPDATE
        ================================= */

        public async Task<VoucherDto> updateVoucher(VoucherUpdateRequestModel model)
        {
            var existing = await _voucherRepository
                .FindFirstOrDefaultAsync(x =>
                    x.Id == model.Id &&
                    !x.IsDeleted);

            if (existing == null)
                throw new BadRequestException(1008);

            if (model.TotalDrAmount != model.TotalCrAmount)
                throw new BadRequestException(9001);

            _mapper.Map(model, existing);

            existing.UpdatedAt = DateTime.UtcNow;
            existing.UpdatedBy = "Admin";

            _w_VoucherRepository.Update(existing);
            await _w_VoucherRepository.SaveChangeAsync();

            return _mapper.Map<VoucherDto>(existing);
        }

        /* ================================
            DELETE (Soft Delete)
        ================================= */

        public async Task<VoucherDto> deleteVoucher(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _voucherRepository
                .FindFirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new BadRequestException(1008);

            await _w_VoucherRepository.SoftDelete(entity, "Admin");
            await _w_VoucherRepository.SaveChangeAsync();

            return _mapper.Map<VoucherDto>(entity);
        }
    }
}