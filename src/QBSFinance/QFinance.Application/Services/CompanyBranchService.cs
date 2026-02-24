using MapsterMapper;
using QFinance.Application.Interfaces;
using QFinance.Application.Middleware;
using QFinance.Domain.DTOs;
using QFinance.Domain.Entities;
using QFinance.Domain.Models.CompanyBranch;
using QFinance.Infrastructure.ReadDB.IRepositories;
using QFinance.Infrastructure.WriteDB.IRepository;

namespace QFinance.Application.Services
{
    public class CompanyBranchService : ICompanyBranchService
    {
        private readonly ICompanyBranchRepository _companyBranchRepository;
        private readonly IW_CompanyBranchRepository _w_companyBranchRepository;
        private readonly IMapper _mapper;

        public CompanyBranchService(
            ICompanyBranchRepository companyBranchRepository,
            IMapper mapper,
            IW_CompanyBranchRepository w_companyBranchRepository)
        {
            _companyBranchRepository = companyBranchRepository;
            _w_companyBranchRepository = w_companyBranchRepository;
            _mapper = mapper;
        }

        // =========================
        // ADD
        // =========================
        public async Task<CompanyBranchDto> addCompanyBranch(CompanyBranchAddRequestModel model)
        {
            // FluentValidation already validates required fields

            var duplicate = await _companyBranchRepository
                .FindFirstOrDefaultAsync(x =>
                    !x.IsDeleted &&
                    x.CompanyId == model.CompanyId &&
                    x.ComapnyBranchName == model.CompanyBranchName);

            if (duplicate != null)
                throw new BadRequestException(6004);

            var entity = _mapper.Map<CompanyBranchEntity>(model);

            entity.CreatedAt = DateTime.UtcNow;
            entity.CreatedBy = "Admin";

            await _w_companyBranchRepository.CreateAsync(entity);

            if (await _w_companyBranchRepository.SaveChangeAsync() <= 0)
                throw new BadRequestException(1009);

            return _mapper.Map<CompanyBranchDto>(entity);
        }

        // =========================
        // DELETE (Soft Delete)
        // =========================
        public async Task<CompanyBranchDto> deleteCompanyBranch(long id)
        {
            var entity = await _companyBranchRepository
        .FindFirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (entity == null)
                throw new BadRequestException(1008);

            await _w_companyBranchRepository.SoftDelete(entity, "Admin");

            if (await _w_companyBranchRepository.SaveChangeAsync() <= 0)
                throw new BadRequestException(1011);

            return _mapper.Map<CompanyBranchDto>(entity);
        }

        // =========================
        // GET ALL
        // =========================
        public async Task<List<CompanyBranchDto>> getAllCompanyBranch()
        {
            var branches = await _companyBranchRepository
        .FindAsync(x => !x.IsDeleted);

            return _mapper.Map<List<CompanyBranchDto>>(branches);
        }

        // =========================
        // GET BY ID
        // =========================
        public async Task<CompanyBranchDto> getCompanyBranchById(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _companyBranchRepository
                .FindFirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new BadRequestException(1008);

            return _mapper.Map<CompanyBranchDto>(entity);
        }

        // =========================
        // UPDATE
        // =========================
        public async Task<CompanyBranchDto> updateCompanyBranch(CompanyBranchUpdateRequestModel model)
        {
            var existingEntity = await _companyBranchRepository
        .FindFirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

            if (existingEntity == null)
                throw new BadRequestException(1008);

            var duplicate = await _companyBranchRepository
                .FindFirstOrDefaultAsync(x =>
                    !x.IsDeleted &&
                    x.CompanyId == model.CompanyId &&
                    x.ComapnyBranchName == model.CompanyBranchName &&
                    x.Id != model.Id);

            if (duplicate != null)
                throw new BadRequestException(6004);

            _mapper.Map(model, existingEntity);

            existingEntity.UpdatedAt = DateTime.UtcNow;
            existingEntity.UpdatedBy = "Admin";

            _w_companyBranchRepository.Update(existingEntity);

            if (await _w_companyBranchRepository.SaveChangeAsync() <= 0)
                throw new BadRequestException(1010);

            return _mapper.Map<CompanyBranchDto>(existingEntity);
        }
    }
}