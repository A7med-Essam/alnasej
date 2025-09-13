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
using AutoMapper.QueryableExtensions;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Implementation
{
    public class ProductionWorkerCategoryServices : IProductionWorkerCategoryServices
    {
        #region Private Properties
        private readonly IProductionWorkerCategoryRepository _productionWorkerCategoryRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        #endregion Private Properties

        #region CTORS
        public ProductionWorkerCategoryServices(IProductionWorkerCategoryRepository productionWorkerCategoryRepository, IMapper mapper, IUnitOfWork uow)
        {
            _productionWorkerCategoryRepository = productionWorkerCategoryRepository;
            _mapper = mapper;
            _uow = uow;
        }
        #endregion CTORS

        #region Public Methods
        public async Task<bool> Create(ProductionWorkerCategoryDto dto)
        {
            var ProductionWorkerCategoryEntity = _mapper.Map<ProductionWorkerCategoryDto, ProductionWorkerCategory>(dto);
            await _productionWorkerCategoryRepository.AddAsync(ProductionWorkerCategoryEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> Delete(int id)
        {
            var ProductionWorkerCategoryEntity = await _productionWorkerCategoryRepository.GetAsync(a => a.Id == id);
            if (ProductionWorkerCategoryEntity == null)
                return false;
            ProductionWorkerCategoryEntity.IsDeleted = true;
            await _productionWorkerCategoryRepository.UpdateAsync(ProductionWorkerCategoryEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<PaginationObject<ProductionWorkerCategoryDto>> GetAll(int pageNum, int pagSize)
        {
            int Skip = (pageNum - 1) * pagSize;
            var list = (await _productionWorkerCategoryRepository.GetListAsync(x=>!x.IsDeleted)).AsQueryable()
                .OrderByDescending(x=>x.Id)
                .ProjectTo<ProductionWorkerCategoryDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(list, pageNum, pagSize);
        }



        public async Task<ProductionWorkerCategoryDto> GetById(int id)
        {
            var ProductionWorkerCategoryEntity = await _productionWorkerCategoryRepository.GetAsync(a => a.Id == id);
            if (ProductionWorkerCategoryEntity == null)
                return null;
            var ProductionWorkerCategoryEntityDto = _mapper.Map<ProductionWorkerCategoryDto>(ProductionWorkerCategoryEntity);
            return ProductionWorkerCategoryEntityDto;
        }

        public async Task<bool> Update(ProductionWorkerCategoryDto dto)
        {
            var ProductionWorkerCategoryEntity = await _productionWorkerCategoryRepository.GetAsync(a => a.Id == dto.Id);
            if (ProductionWorkerCategoryEntity == null)
                return false;
            ProductionWorkerCategoryEntity = _mapper.Map<ProductionWorkerCategory>(dto);
            await _productionWorkerCategoryRepository.UpdateAsync(ProductionWorkerCategoryEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;

        }

        #endregion Public Methods
    }
}
