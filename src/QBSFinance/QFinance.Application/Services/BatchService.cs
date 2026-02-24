using MapsterMapper;
using QFinance.Application.Interfaces;
using QFinance.Application.Middleware;
using QFinance.Domain.DTOs;
using QFinance.Domain.Entities;
using QFinance.Domain.Entities.CoreAccount;
using QFinance.Domain.RequestModels.Bank;
using QFinance.Domain.RequestModels.Batch;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.ReadDB.IRepositories;
using QFinance.Infrastructure.ReadDB.Repositories;
using QFinance.Infrastructure.WriteDB.IRepository;
using QFinance.Infrastructure.WriteDB.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.Services
{
    public class BatchService : IBatchService
    {
        private readonly IBatchRepository _batchRepository;
        private readonly IW_BatchRepository _w_BatchRepository;
        private readonly IMapper _mapper;

        public BatchService(IBatchRepository batchRepository, IMapper mapper, IW_BatchRepository w_BatchRepository)
        {
            _batchRepository = batchRepository;
            _w_BatchRepository = w_BatchRepository;
            _mapper = mapper;
        }

        public async Task<List<BatchDto>> getAllBatch()
        {
            var data = await _batchRepository.FindAsync(null);
            return _mapper.Map<List<BatchDto>>(data);
        }

        public async Task<BatchDto> getBatchById(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _batchRepository
                .FindFirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new BadRequestException(1008);

            return _mapper.Map<BatchDto>(entity);
        }

        public async Task<BatchDto> addBatch(BatchAddRequestModel model)
        {
            var duplicate = await _batchRepository
            .FindFirstOrDefaultAsync(x =>
            !x.IsDeleted &&
            (x.BatchName == model.BatchName) &&
            x.CompanyId == model.CompanyId &&
            x.BranchId == model.BranchId);

            if (duplicate != null)
                throw new BadRequestException(6004);

            var entity = _mapper.Map<BatchEntity>(model);

            entity.CreatedAt = DateTime.UtcNow;
            entity.CreatedBy = "Admin";

            await _w_BatchRepository.CreateAsync(entity);
            await _w_BatchRepository.SaveChangeAsync();

            return _mapper.Map<BatchDto>(entity);
        }

        public async Task<BatchDto> updateBatch(BatchUpdateRequestModel model)
        {
            // FluentValidation already validates:
            // - Id > 0
            // - BankName not empty
            // - BankCode not empty
            // - CompanyId valid
            // - BranchId valid

            var existingEntity = await _batchRepository
                .FindFirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

            if (existingEntity == null)
                throw new BadRequestException(1008);

            var duplicate = await _batchRepository
                .FindFirstOrDefaultAsync(x =>
                    !x.IsDeleted &&
                    (x.BatchName == model.BatchName) &&
                    x.CompanyId == model.CompanyId &&
                    x.BranchId == model.BranchId &&
                    x.Id != model.Id);

            if (duplicate != null)
                throw new BadRequestException(6004);

            // Map updated fields
            _mapper.Map(model, existingEntity);

            existingEntity.UpdatedAt = DateTime.UtcNow;
            existingEntity.UpdatedBy = "Admin";

            _w_BatchRepository.Update(existingEntity);
            await _w_BatchRepository.SaveChangeAsync();

            return _mapper.Map<BatchDto>(existingEntity);
        }

        public async Task<BatchDto> deleteBatch(long id)
        {
            if (id <= 0)
                throw new BadRequestException(1002);

            var entity = await _batchRepository
                .FindFirstOrDefaultAsync(x =>
                    x.Id == id);

            if (entity == null)
                throw new BadRequestException(1008);

            await _w_BatchRepository.SoftDelete(entity, "Admin");
            await _w_BatchRepository.SaveChangeAsync();

            return _mapper.Map<BatchDto>(entity);
        }
    }
}
