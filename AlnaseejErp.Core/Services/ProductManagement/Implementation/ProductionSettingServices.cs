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
    public class ProductionSettingServices : IProductionSettingServices
    {
        #region Private Properties
        private readonly IProductionSettingRepository _productionSettingRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        #endregion Private Properties

        #region CTORS
        public ProductionSettingServices(IProductionSettingRepository productionSettingRepository, IMapper mapper, IUnitOfWork uow)
        {
            _productionSettingRepository = productionSettingRepository;
            _mapper = mapper;
            _uow = uow;
        }
        #endregion CTORS

      
        #region Public Methods
        public async Task<bool> Create(ProductionSettingCreateDto dto)
        {
            var ProductionSettingEntity = _mapper.Map<ProductionSettingCreateDto, ProductionSetting>(dto);
            await _productionSettingRepository.AddAsync(ProductionSettingEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> Delete(int id)
        {
            var ProductionSettingEntity = await _productionSettingRepository.GetAsync(a => a.Id == id);
            if (ProductionSettingEntity == null)
                return false;
            ProductionSettingEntity.IsDeleted = true;
            await _productionSettingRepository.UpdateAsync(ProductionSettingEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<PaginationObject<ProductionSettingDto>> GetAll(int pageNum, int pagSize)
        {
            var list = (await _productionSettingRepository.GetListIncludesAsync(x => true, x => x.Branch, x => x.Operation, x => x.StoreOutNavigation, x => x.StoreInNavigation)).AsQueryable()
                .OrderByDescending(x => x.Id)
                .ProjectTo<ProductionSettingDto>(_mapper.ConfigurationProvider);
           return Shared.Helpers.PaginationHelper.Create(list, pageNum, pagSize);

        }

        public PaginationObject<ProductionSettingDto> GetAllFilterd(ProductionSettingSearchDto iSrchDto, int pageNum, int pagSize)
        {

            var predicate = PredicateBuilder.New<ProductionSetting>();
            predicate = predicate.And(x => !x.IsDeleted);

            if (iSrchDto != null)
            {
                if (iSrchDto.BranchId.HasValue && iSrchDto.BranchId != 0)
                    predicate = predicate.And(x => x.BranchId == iSrchDto.BranchId);
                if (iSrchDto.OperationId.HasValue && iSrchDto.OperationId != 0)
                    predicate = predicate.And(x => x.OperationId == iSrchDto.OperationId);
                if (iSrchDto.StoreFinish.HasValue && iSrchDto.StoreFinish != 0)
                    predicate = predicate.And(x => x.StoreFinish == iSrchDto.StoreFinish);
                if (iSrchDto.StoreIn.HasValue && iSrchDto.StoreIn!= 0)
                    predicate = predicate.And(x => x.StoreIn == iSrchDto.StoreIn);
                if (iSrchDto.StoreOut.HasValue && iSrchDto.StoreOut != 0)
                    predicate = predicate.And(x => x.StoreOut == iSrchDto.StoreOut); ;
            }
            int Skip = (pageNum - 1) * pagSize;
            var ProductionSettingsList = _productionSettingRepository.GetList(predicate)
                           .OrderByDescending(x => x.Id)
                .ProjectTo<ProductionSettingDto>(_mapper.ConfigurationProvider);
           
             return Shared.Helpers.PaginationHelper.Create(ProductionSettingsList, pageNum, pagSize);

        }

        public async Task<ProductionSettingCreateDto> GetById(int id)
        {
            var ProductionSettingEntity = await _productionSettingRepository.GetAsync(a => a.Id == id);
            if (ProductionSettingEntity == null)
                return null;
            var ProductionSettingEntityDto = _mapper.Map<ProductionSettingCreateDto>(ProductionSettingEntity);
            return ProductionSettingEntityDto;
        }

        public async Task<bool> Update(ProductionSettingCreateDto dto)
        {
            var ProductionSettingEntity = await _productionSettingRepository.GetAsync(a => a.Id == dto.Id);
            if (ProductionSettingEntity == null)
                return false;
            ProductionSettingEntity = _mapper.Map<ProductionSetting>(dto);
            await _productionSettingRepository.UpdateAsync(ProductionSettingEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;

        }

        #endregion Public Methods
    }
}
