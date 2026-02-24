using MapsterMapper;
using QFinance.Application.Interfaces;
using QFinance.Application.Middleware;
using QFinance.Domain.DTOs.ChartOfAccount;
using QFinance.Domain.Entities.CoreAccount;
using QFinance.Domain.RequestModels.ChartOfAccount;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;

namespace QFinance.Application.Services
{
    public class CoaService : ICoaService
    {
        private readonly ICoaRepository _coaRepository;
        private readonly IW_CoaRepository _w_CoaRepository;
        private readonly IMapper _mapper;

        public CoaService(ICoaRepository coaRepository, IMapper mapper, IW_CoaRepository w_CoaRepository)
        {
            _coaRepository = coaRepository;
            _w_CoaRepository = w_CoaRepository;
            _mapper = mapper;
        }

        public async Task<List<CoaDto>> getAllCoa()
        {
            var data = await _coaRepository.FindAsync(null);
            return _mapper.Map<List<CoaDto>>(data);
        }

        public async Task<CoaDto> getCoaById(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _coaRepository
                .FindFirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new BadRequestException(1008);

            return _mapper.Map<CoaDto>(entity);
        }

        public async Task<CoaDto> addCoa(CoaAddRequestModel model)
        {
            var duplicate = await _coaRepository
            .FindFirstOrDefaultAsync(x =>
            !x.IsDeleted &&
            (x.CoaName == model.CoaName ||
                     x.Code == model.Code || x.ParentId == model.ParentId || x.CoaTypeId == model.CoaTypeId || x.IsParent == model.IsParent) &&
            x.CompanyId == model.CompanyId &&
            x.BranchId == model.BranchId);

            if (duplicate != null)
                throw new BadRequestException(7004);

            var entity = _mapper.Map<CoaEntity>(model);

            entity.CreatedAt = DateTime.UtcNow;
            entity.CreatedBy = "Admin";

            await _w_CoaRepository.CreateAsync(entity);
            await _w_CoaRepository.SaveChangeAsync();

            return _mapper.Map<CoaDto>(entity);
        }

        public async Task<CoaDto> updateCoa(CoaUpdateRequestModel model)
        {
            // FluentValidation already validates:
            // - Id > 0
            // - BankName not empty
            // - BankCode not empty
            // - CompanyId valid
            // - BranchId valid

            var existingEntity = await _coaRepository
                .FindFirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

            if (existingEntity == null)
                throw new BadRequestException(1008);

            var duplicate = await _coaRepository
                .FindFirstOrDefaultAsync(x =>
                    !x.IsDeleted &&
                    (x.CoaName == model.CoaName ||
                     x.Code == model.Code || x.ParentId == model.ParentId || x.CoaTypeId == model.CoaTypeId || x.IsParent == model.IsParent) &&
                    x.CompanyId == model.CompanyId &&
                    x.BranchId == model.BranchId &&
                    x.Id != model.Id);

            if (duplicate != null)
                throw new BadRequestException(7004);

            // Map updated fields
            _mapper.Map(model, existingEntity);

            existingEntity.UpdatedAt = DateTime.UtcNow;
            existingEntity.UpdatedBy = "Admin";

            _w_CoaRepository.Update(existingEntity);
            await _w_CoaRepository.SaveChangeAsync();

            return _mapper.Map<CoaDto>(existingEntity);
        }

        public async Task<CoaDto> deleteCoa(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _coaRepository
                .FindFirstOrDefaultAsync(x =>
                    x.Id == id);

            if (entity == null)
                throw new BadRequestException(1008);

            await _w_CoaRepository.SoftDelete(entity, "Admin");
            await _w_CoaRepository.SaveChangeAsync();

            return _mapper.Map<CoaDto>(entity);
        }
    }
}