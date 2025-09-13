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
    public class ProductionWorkerServices : IProductionWorkerServices
    {
        #region Private Properties
        private readonly IProductionWorkerRepository _productionWorkerRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        #endregion Private Properties

        #region CTORS
        public ProductionWorkerServices(IProductionWorkerRepository productionWorkerRepository, IMapper mapper, IUnitOfWork uow)
        {
            _productionWorkerRepository = productionWorkerRepository;
            _mapper = mapper;
            _uow = uow;
        }
        #endregion CTORS

        #region Public Methods
        public async Task<string> Create(ProductionWorkerCreateDto dto)
        {
            var existedWorker = _productionWorkerRepository.Get(x => x.WorkerId == dto.WorkerId);
            if (existedWorker != null)
                return "Worker Already exist";
            var ProductionWorkerEntity = _mapper.Map<ProductionWorkerCreateDto, ProductionWorker>(dto);
            await _productionWorkerRepository.AddAsync(ProductionWorkerEntity);
            var result = await _uow.SaveChangeAsync();
            return "";
        }

        public async Task<bool> Delete(int id)
        {
            var ProductionWorkerEntity = await _productionWorkerRepository.GetAsync(a => a.WorkerId == id);
            if (ProductionWorkerEntity == null)
                return false;
            ProductionWorkerEntity.IsDeleted = true;
            await _productionWorkerRepository.UpdateAsync(ProductionWorkerEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<PaginationObject<ProductionWorkerDto>> GetAll(int pageNum, int pagSize)
        {
            int Skip = (pageNum - 1) * pagSize;
            var list = (await _productionWorkerRepository.GetListIncludesAsync(x=>!x.IsDeleted , x=>x.Worker)).AsQueryable()
                .OrderByDescending(x=>x.WorkerId)
                .ProjectTo<ProductionWorkerDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(list, pageNum, pagSize);
        }



        public async Task<ProductionWorkerCreateDto> GetById(int id)
        {
            var ProductionWorkerEntity = await _productionWorkerRepository.GetAsync(a => a.WorkerId == id);
            if (ProductionWorkerEntity == null)
                return null;
            var ProductionWorkerEntityDto = _mapper.Map<ProductionWorkerCreateDto>(ProductionWorkerEntity);
            return ProductionWorkerEntityDto;
        }

        public async Task<bool> Update(ProductionWorkerCreateDto dto)
        {
            var ProductionWorkerEntity = await _productionWorkerRepository.GetAsync(a => a.WorkerId == dto.WorkerId);
            if (ProductionWorkerEntity == null)
                return false;
            ProductionWorkerEntity = _mapper.Map<ProductionWorker>(dto);
            await _productionWorkerRepository.UpdateAsync(ProductionWorkerEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;

        }
        public PaginationObject<ProductionWorkerDto> GetAllFilterd(ProductionWorkerSearchDto iSrchDto, int pageNum, int pagSize)
        {

            var predicate = PredicateBuilder.New<ProductionWorker>();
            predicate = predicate.And(x => !x.IsDeleted);

            if (iSrchDto != null)
            {
                if (iSrchDto.WorkerCategoryId.HasValue && iSrchDto.WorkerCategoryId !=0)
                    predicate = predicate.And(x => x.WorkerCategoryId == iSrchDto.WorkerCategoryId);
                if (iSrchDto.WorkerId.HasValue && iSrchDto.WorkerId != 0)
                    predicate = predicate.And(x => x.WorkerId == iSrchDto.WorkerId);
                if (iSrchDto.MachineId.HasValue && iSrchDto.MachineId != 0)
                    predicate = predicate.And(x => x.MachineId == iSrchDto.MachineId);
            }
            int Skip = (pageNum - 1) * pagSize;
            var ProductionOperationsTypesList = _productionWorkerRepository.GetList(predicate) //GetListIncluding(x=>x.Employee, predicate);
              .OrderByDescending(x => x.WorkerId)
                .ProjectTo<ProductionWorkerDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(ProductionOperationsTypesList, pageNum, pagSize);

        }


        #endregion Public Methods
    }
}
