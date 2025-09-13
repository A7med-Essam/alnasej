using AlnaseejErp.Core.Services.ProductManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Implementation
{
    public class ProductionOperationsTypeServices : IProductionOperationsTypeServices
    {
        #region Private Properties
        private readonly IProductionOperationsTypeRepository _productionOperationsTypeRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        #endregion Private Properties

        #region CTORS
        public ProductionOperationsTypeServices(IProductionOperationsTypeRepository productionOperationsTypeRepository, IMapper mapper, IUnitOfWork uow)
        {
            _productionOperationsTypeRepository = productionOperationsTypeRepository;
            _mapper = mapper;
            _uow = uow;
        }
        #endregion CTORS

        #region Public Methods
        public async Task<bool> Create(ProductionOperationsTypeDto dto)
        {
            var ProductionOperationsTypeEntity = _mapper.Map<ProductionOperationsTypeDto, ProductionOperationsType>(dto);
            await _productionOperationsTypeRepository.AddAsync(ProductionOperationsTypeEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> Delete(int id)
        {
            var ProductionOperationsTypeEntity = await _productionOperationsTypeRepository.GetAsync(a => a.Id == id);
            if (ProductionOperationsTypeEntity == null)
                return false;
            ProductionOperationsTypeEntity.IsDeleted = true;
            await _productionOperationsTypeRepository.UpdateAsync(ProductionOperationsTypeEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<PaginationObject<ProductionOperationsTypeDto>> GetAll(int pageNum, int pagSize)
        {
            int Skip = (pageNum - 1) * pagSize;
            var res =( await _productionOperationsTypeRepository.GetAllAsync())
                .OrderByDescending(x => x.Id).ProjectTo<ProductionOperationsTypeDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pagSize);
        }

        public PaginationObject<ProductionOperationsTypeDto> GetAllFilterd(ProductionOperationsTypeSearchDto iSrchDto, int pageNum, int pagSize)
        {

            var predicate = PredicateBuilder.New<ProductionOperationsType>();
            predicate = predicate.And(x => !x.IsDeleted);

            if (iSrchDto != null)
            {
                if (!String.IsNullOrEmpty(iSrchDto.ArabicName))
                    predicate = predicate.And(x => x.ArabicName.Contains(iSrchDto.ArabicName));
                if (!String.IsNullOrEmpty(iSrchDto.EnglishName))
                    predicate = predicate.And(x => x.ArabicName.Contains(iSrchDto.EnglishName));
                if (iSrchDto.Id != 0)
                    predicate = predicate.And(x => x.Id == iSrchDto.Id);
            }
            int Skip = (pageNum - 1) * pagSize;
            var res = _productionOperationsTypeRepository.GetList(predicate)
                .OrderByDescending(x => x.Id).ProjectTo<ProductionOperationsTypeDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pagSize);

        }

        public async Task<ProductionOperationsTypeDto> GetById(int id)
        {
            var ProductionOperationsTypeEntity = await _productionOperationsTypeRepository.GetAsync(a => a.Id == id);
            if (ProductionOperationsTypeEntity == null)
                return null;
            var ProductionOperationsTypeEntityDto = _mapper.Map<ProductionOperationsTypeDto>(ProductionOperationsTypeEntity);
            return ProductionOperationsTypeEntityDto;
        }

        public async Task<bool> Update(ProductionOperationsTypeDto dto)
        {
            var ProductionOperationsTypeEntity = await _productionOperationsTypeRepository.GetAsync(a => a.Id == dto.Id);
            if (ProductionOperationsTypeEntity == null)
                return false;
            ProductionOperationsTypeEntity = _mapper.Map<ProductionOperationsType>(dto);
            await _productionOperationsTypeRepository.UpdateAsync(ProductionOperationsTypeEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;

        }

        #endregion Public Methods
    }
}
