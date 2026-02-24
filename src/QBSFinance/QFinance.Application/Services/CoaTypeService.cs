using MapsterMapper;
using QFinance.Application.Interfaces;
using QFinance.Application.Middleware;
using QFinance.Domain.DTOs.ChartOfAccountType;
using QFinance.Domain.Entities.CoreAccount;
using QFinance.Domain.RequestModels.ChartOfAccountType;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;

namespace QFinance.Application.Services
{
    public class CoaTypeService : ICoaTypeService
    {
        private readonly ICoaTypeRepository _coaTypeRepository;
        private readonly IW_CoaTypeRepository _w_CoaTypeRepository;
        private readonly IMapper _mapper;

        public CoaTypeService(ICoaTypeRepository coaTypeRepository, IMapper mapper, IW_CoaTypeRepository w_CoaTypeRepository)
        {
            _coaTypeRepository = coaTypeRepository;
            _w_CoaTypeRepository = w_CoaTypeRepository;
            _mapper = mapper;
        }

        public async Task<List<CoaTypeDto>> getAllCoaType()
        {
            var data = await _coaTypeRepository.FindAsync(null);
            return _mapper.Map<List<CoaTypeDto>>(data);
        }

        public async Task<CoaTypeDto> getCoaTypeById(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _coaTypeRepository
                .FindFirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new BadRequestException(1008);

            return _mapper.Map<CoaTypeDto>(entity);
        }

        public async Task<CoaTypeDto> addCoaType(CoaTypeAddRequestModel model)
        {
            var duplicate = await _coaTypeRepository
            .FindFirstOrDefaultAsync(x =>
            !x.IsDeleted &&
            (x.Title == model.Title ||
             x.Code == model.Code || x.DefaultBalance == model.DefaultBalance || x.ItemType == model.ItemType) &&
            x.CompanyId == model.CompanyId &&
            x.BranchId == model.BranchId);

            if (duplicate != null)
                throw new BadRequestException(7004);

            var entity = _mapper.Map<CoaTypeEntity>(model);

            entity.CreatedAt = DateTime.UtcNow;
            entity.CreatedBy = "Admin";

            await _w_CoaTypeRepository.CreateAsync(entity);
            await _w_CoaTypeRepository.SaveChangeAsync();

            return _mapper.Map<CoaTypeDto>(entity);
        }

        public async Task<CoaTypeDto> updateCoaType(CoaTypeUpdateRequestModel model)
        {
            // FluentValidation already validates:
            // - Id > 0
            // - BankName not empty
            // - BankCode not empty
            // - CompanyId valid
            // - BranchId valid

            var existingEntity = await _coaTypeRepository
                .FindFirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

            if (existingEntity == null)
                throw new BadRequestException(1008);

            var duplicate = await _coaTypeRepository
                .FindFirstOrDefaultAsync(x =>
                    !x.IsDeleted &&
                    (x.Title == model.Title ||
                     x.Code == model.Code || x.DefaultBalance == model.DefaultBalance || x.ItemType == model.ItemType) &&
                    x.CompanyId == model.CompanyId &&
                    x.BranchId == model.BranchId &&
                    x.Id != model.Id);

            if (duplicate != null)
                throw new BadRequestException(7004);

            // Map updated fields
            _mapper.Map(model, existingEntity);

            existingEntity.UpdatedAt = DateTime.UtcNow;
            existingEntity.UpdatedBy = "Admin";

            _w_CoaTypeRepository.Update(existingEntity);
            await _w_CoaTypeRepository.SaveChangeAsync();

            return _mapper.Map<CoaTypeDto>(existingEntity);
        }

        public async Task<CoaTypeDto> deleteCoaType(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _coaTypeRepository
                .FindFirstOrDefaultAsync(x =>
                    x.Id == id);

            if (entity == null)
                throw new BadRequestException(1008);

            await _w_CoaTypeRepository.SoftDelete(entity, "Admin");
            await _w_CoaTypeRepository.SaveChangeAsync();

            return _mapper.Map<CoaTypeDto>(entity);
        }
    }
}