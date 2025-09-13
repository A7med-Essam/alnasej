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
    public class ProductionLineServices : IProductionLineServices
    {
        #region Private Properties
        private readonly IProductionLineRepository _productionLineRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        #endregion Private Properties

        #region CTORS
        public ProductionLineServices(IProductionLineRepository productionLineRepository, IMapper mapper, IUnitOfWork uow)
        {
            _productionLineRepository = productionLineRepository;
            _mapper = mapper;
            _uow = uow;
        }
        #endregion CTORS

   

        #region Public Methods
        public async Task<bool> Create(ProductionLineDto dto)
        {
            var ProductionLineEntity = _mapper.Map<ProductionLineDto, ProductionLine>(dto);
            await _productionLineRepository.AddAsync(ProductionLineEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> Delete(int id)
        {
            var ProductionLineEntity = await _productionLineRepository.GetAsync(a => a.Id == id);
            if (ProductionLineEntity == null)
                return false;
            ProductionLineEntity.IsDeleted = true;
            await _productionLineRepository.UpdateAsync(ProductionLineEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<PaginationObject<ProductionLineDto>> GetAll(int pageNum, int pagSize)
        {
            var list = (await _productionLineRepository.GetAllAsync(x=>!x.IsDeleted)).OrderByDescending(x=>x.Id)
                .ProjectTo<ProductionLineDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(list, pageNum, pagSize);
        }

        public async Task<ProductionLineDto> GetById(int id)
        {
            var ProductionLineEntity = await _productionLineRepository.GetAsync(a => a.Id == id);
            if (ProductionLineEntity == null)
                return null;
            var ProductionLineEntityDto = _mapper.Map<ProductionLineDto>(ProductionLineEntity);
            return ProductionLineEntityDto;
        }

        public async Task<bool> Update(ProductionLineDto dto)
        {
            var ProductionLineEntity = await _productionLineRepository.GetAsync(a => a.Id == dto.Id);
            if (ProductionLineEntity == null)
                return false;
            ProductionLineEntity = _mapper.Map<ProductionLine>(dto);
            await _productionLineRepository.UpdateAsync(ProductionLineEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;

        }

        #endregion Public Methods
    }
}
