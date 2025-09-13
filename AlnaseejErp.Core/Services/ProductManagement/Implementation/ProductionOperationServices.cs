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
    public class ProductionOperationServices : IProductionOperationServices
    {
        #region Private Properties
        private readonly IProductionOperationRepository _productionOperationRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        #endregion Private Properties

        #region CTORS
        public ProductionOperationServices(IProductionOperationRepository productionOperationRepository, IMapper mapper, IUnitOfWork uow)
        {
            _productionOperationRepository = productionOperationRepository;
            _mapper = mapper;
            _uow = uow;
        }
        #endregion CTORS

   

        #region Public Methods
        public async Task<bool> Create(ProductionOperationCreateDto dto)
        {
            var ProductionOperationEntity = _mapper.Map<ProductionOperationCreateDto, ProductionOperation>(dto);
            await _productionOperationRepository.AddAsync(ProductionOperationEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> Delete(int id)
        {
            var ProductionOperationEntity = await _productionOperationRepository.GetAsync(a => a.Id == id);
            if (ProductionOperationEntity == null)
                return false;
            ProductionOperationEntity.IsDeleted = true;
            await _productionOperationRepository.UpdateAsync(ProductionOperationEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<PaginationObject<ProductionOperationDto>> GetAll(int pageNum, int pagSize)
        {

            int Skip = (pageNum - 1) * pagSize;
            var list = (await _productionOperationRepository.GetListIncludesAsync(x=>!x.IsDeleted , i=>i.ProductionLine )).AsQueryable()
                .OrderByDescending(x=>x.Id).ProjectTo<ProductionOperationDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(list, pageNum, pagSize);
        }

        public async Task<ProductionOperationCreateDto> GetById(int id)
        {
            var ProductionOperationEntity = await _productionOperationRepository.GetAsync(a => a.Id == id && !a.IsDeleted);
            if (ProductionOperationEntity == null)
                return null;
            var ProductionOperationEntityDto = _mapper.Map<ProductionOperationCreateDto>(ProductionOperationEntity);
            return ProductionOperationEntityDto;
        }

        public async Task<bool> Update(ProductionOperationCreateDto dto)
        {
            var ProductionOperationEntity = await _productionOperationRepository.GetAsync(a => a.Id == dto.Id);
            if (ProductionOperationEntity == null)
                return false;
            ProductionOperationEntity = _mapper.Map<ProductionOperation>(dto);
            await _productionOperationRepository.UpdateAsync(ProductionOperationEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;

        }

        public PaginationObject<ProductionOperationDto> GetAllFilterd(ProductionOperationSearchDto iSrchDto, int pageNum, int pagSize)
        {

            var predicate = PredicateBuilder.New<ProductionOperation>();
            predicate = predicate.And(x => !x.IsDeleted);

            if (iSrchDto != null)
            {
                if (!String.IsNullOrEmpty(iSrchDto.ArabicName))
                    predicate = predicate.And(x => x.ArabicName.Contains(iSrchDto.ArabicName));
                if (!String.IsNullOrEmpty(iSrchDto.EnglishName))
                    predicate = predicate.And(x => x.ArabicName.Contains(iSrchDto.EnglishName));
               }
            int Skip = (pageNum - 1) * pagSize;
            var ProductionOperationsTypesList = _productionOperationRepository.GetList(predicate)
                .OrderByDescending(x=>x.Id).ProjectTo<ProductionOperationDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(ProductionOperationsTypesList, pageNum, pagSize);

        }

        #endregion Public Methods
    }
}
