using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.Helpers;
using AutoMapper.QueryableExtensions;

namespace AlnaseejErp.Core.Services.MainSystem.Implementation
{
    public class BranchesServices : IBranchesServices
    {
        private readonly IBranchesRepository _branchRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;


        public BranchesServices(IBranchesRepository branchesRepository, IMapper mapper, IUnitOfWork uow)
        {
            _branchRepository = branchesRepository;
            _mapper = mapper;
            _uow = uow;
        }


        public async Task<bool> Create(BranchesDto branchesDto)
        {
            try
            {
                var brancheEntity = _mapper.Map<TblBranch>(branchesDto);
                await _branchRepository.AddAsync(brancheEntity);
                return await _uow.SaveChangeAsync() > 0;
            }
            catch (Exception ex)
            {
                return false;
            }

        }


        public async Task<bool> Delete(int Id)
        {
            try
            {

                var brancheEntity = await _branchRepository.GetAsync(a => a.FId == Id);
                brancheEntity.FDeleted = true;
                await _branchRepository.UpdateAsync(brancheEntity);
                return await _uow.SaveChangeAsync() > 0;

            }
            catch (Exception ex)
            {

                return false;
            }
        }

        public async Task<PaginationObject<BranchesDto>> GetAll(int pageNum, int pagSize)
        {
            try
            {
                //int Skip = (pageNum - 1) * pagSize;
                var BranchEntity =( await _branchRepository.GetAllAsync(a => !a.FDeleted.Value)).OrderByDescending(x=>x.FId).ProjectTo<BranchesDto>(_mapper.ConfigurationProvider);
                //if (BranchEntity == null)
                //    return null;
                //var BranchesList = _mapper.Map<List<BranchesDto>>(
                //    BranchEntity.OrderByDescending(a => a.FId));
                //return new PaginationObject<BranchesDto>(BranchesList, BranchesList.Count,pageNum,pageNum);

                return PaginationHelper.Create(BranchEntity, pageNum, pagSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<BranchesDto> GetById(int id)
        {
            var BranchEntity = await _branchRepository .GetAsync(a => a.FId == id);
            if (BranchEntity == null)
                return null;
            return _mapper.Map<BranchesDto>(BranchEntity);
        }

        public async Task<bool> Update(BranchesDto branchesDto)
        {
            try
            {
                var brancheEntity = await _branchRepository.GetAsync(a => a.FId == branchesDto.FId);
                if (brancheEntity == null)
                    return false;
                brancheEntity = _mapper.Map<TblBranch>(branchesDto);
                await _branchRepository.UpdateAsync(brancheEntity);
                return await _uow.SaveChangeAsync() > 0;
            }
            catch (Exception ex)
            {

                return false;
            }
           
        }
    }
}
