using AlnaseejErp.Core.Services.ProductManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper.QueryableExtensions;

namespace AlnaseejErp.Core.Services.ProductManagement.Implementation
{
    public class ManCostServices : IManCostServices
    {
        #region Private Properties
        private readonly IManCostRepository _manCostRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        #endregion Private Properties

        #region CTORS
        public ManCostServices(IManCostRepository manCostRepository, IMapper mapper, IUnitOfWork uow)
        {
            _manCostRepository = manCostRepository;
            _mapper = mapper;
            _uow = uow;
        }
        #endregion CTORS

   

        #region Public Methods
        public async Task<bool> Create(ManCostCreateDto dto)
        {
            var ManCostEntity = _mapper.Map<ManCostCreateDto, ManCost>(dto);
            
            await _manCostRepository.AddAsync(ManCostEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> Delete(int id)
        {
            var ManCostEntity = await _manCostRepository.GetAsync(a => a.CostId == id);
            if (ManCostEntity == null)
                return false;
            ManCostEntity.IsDeleted = true;
            await _manCostRepository.UpdateAsync(ManCostEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<PaginationObject<ManCostDto>> GetAll(int pageNum, int pagSize)
        {
            int Skip = (pageNum - 1) * pagSize;
            var list = (await _manCostRepository.GetListIncludesAsync(x=>!x.IsDeleted, x=>x.Account)).AsQueryable()
                .OrderByDescending(x=>x.CostId).ProjectTo<ManCostDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(list, pageNum, pagSize);
        }

        public async Task<ManCostCreateDto> GetById(int id)
        {
            var ManCostEntity = await _manCostRepository.GetAsync(a => a.CostId == id);
            if (ManCostEntity == null)
                return null;
            var ManCostEntityDto = _mapper.Map<ManCostCreateDto>(ManCostEntity);
            return ManCostEntityDto;
        }

        public async Task<bool> Update(ManCostCreateDto dto)
        {
            var ManCostEntity = await _manCostRepository.GetAsync(a => a.CostId == dto.CostId);
            if (ManCostEntity == null)
                return false;
            ManCostEntity = _mapper.Map<ManCost>(dto);
            await _manCostRepository.UpdateAsync(ManCostEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;

        }

        public PaginationObject<ManCostDto> GetAllFilterd(int pageNum, int pagSize)
        {

            var predicate = PredicateBuilder.New<ManCost>();
            predicate = predicate.And(x => !x.IsDeleted);
            int Skip = (pageNum - 1) * pagSize;
            var ManCostsTypesList = _manCostRepository.GetList(predicate).OrderByDescending(x=>x.CostId)
                .ProjectTo<ManCostDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(ManCostsTypesList, pageNum, pagSize);
        }

        #endregion Public Methods
    }
}
