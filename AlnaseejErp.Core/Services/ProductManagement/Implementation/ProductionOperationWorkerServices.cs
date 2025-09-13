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
    public class ProductionOperationWorkerServices : IProductionOperationWorkerServices
    {
        #region Private Properties
        private readonly IProductionOperationWorkerRepository _productionOperationWorkerRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        #endregion Private Properties

        #region CTORS
        public ProductionOperationWorkerServices(IProductionOperationWorkerRepository productionOperationWorkerRepository, IMapper mapper, IUnitOfWork uow)
        {
            _productionOperationWorkerRepository = productionOperationWorkerRepository;
            _mapper = mapper;
            _uow = uow;
        }
        #endregion CTORS

    

        #region Public Methods
        public async Task<string> Create(ProductionOperationWorkerCreateDto dto)
        {
            var entity = _mapper.Map<ProductionOperationWorkerCreateDto, ProductionOperationWorker>(dto);
            if (IsExist(entity))
                return "Productio Operation Worker is Already exist";
            await _productionOperationWorkerRepository.AddAsync(entity);
            var result = await _uow.SaveChangeAsync();
            return result > 0 ? "" : "something went wrong";
        }
        public bool IsExist(ProductionOperationWorker entity)
        {
            return _productionOperationWorkerRepository.Get(x => x.WorkerId == entity.WorkerId && x.ProductionOperationId == entity.ProductionOperationId) != null;
        }
        public async Task<bool> Delete(int id)
        {
            var ProductionOperationWorkerEntity = await _productionOperationWorkerRepository.GetAsync(a => a.Id ==id);
            if (ProductionOperationWorkerEntity == null)
                return false;
            ProductionOperationWorkerEntity.IsDeleted = true;
            await _productionOperationWorkerRepository.UpdateAsync(ProductionOperationWorkerEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<PaginationObject<ProductionOperationWorkerDto>> GetAll(int pageNum, int pagSize)
        {
            int Skip = (pageNum - 1) * pagSize;
            var list = (await _productionOperationWorkerRepository.GetAllAsync())
                .OrderByDescending(x=>x.Id)
                .ProjectTo<ProductionOperationWorkerDto>(_mapper.ConfigurationProvider);

            return Shared.Helpers.PaginationHelper.Create(list, pageNum, pagSize);



        }

        public PaginationObject<ProductionOperationWorkerDto> GetAllFilterd(ProductionOperationWorkerSearchDto iSrchDto, int pageNum, int pagSize)
        {

            var predicate = PredicateBuilder.New<ProductionOperationWorker>();
            predicate = predicate.And(x => true);

            if (iSrchDto != null)
            {
                if (iSrchDto.ProductionOperationId.HasValue && iSrchDto.ProductionOperationId !=0)
                    predicate = predicate.And(x => x.ProductionOperationId == iSrchDto.ProductionOperationId);
             }
            var ProductionOperationWorkersList = _productionOperationWorkerRepository.GetListIncluding2(predicate,x=>x.ProductionOperation , i=>i.Worker )
                .OrderByDescending(x=>x.Id)
                .ProjectTo<ProductionOperationWorkerDto>(_mapper.ConfigurationProvider);

           return Shared.Helpers.PaginationHelper.Create(ProductionOperationWorkersList, pageNum, pagSize);


        }

        public async Task<ProductionOperationWorkerCreateDto> GetById(int id)
        {
            var ProductionOperationWorkerEntity = await _productionOperationWorkerRepository.GetListIncluding2(a => a.Id == id,p=>p.ProductionOperation,pw=>pw.Worker).FirstOrDefaultAsync();
            if (ProductionOperationWorkerEntity == null)
                return null;
            var ProductionOperationWorkerEntityDto = _mapper.Map<ProductionOperationWorkerCreateDto>(ProductionOperationWorkerEntity);
            return ProductionOperationWorkerEntityDto;
        }

        public async Task<string> Update(ProductionOperationWorkerCreateDto dto)
        {
            var ProductionOperationWorkerEntity = await _productionOperationWorkerRepository.GetAsync(a => a.Id == dto.Id);
            if (ProductionOperationWorkerEntity == null)
                return "Something went wrong";
            ProductionOperationWorkerEntity.ProductionOperationId = dto.ProductionOperationId;
            ProductionOperationWorkerEntity.Bind = dto.Bind = dto.Bind;
            ProductionOperationWorkerEntity.WorkerId = dto.WorkerId;
            ProductionOperationWorkerEntity.Description = dto.Description;
            //if (IsExist(ProductionOperationWorkerEntity))
            //    return "Productio Operation Worker is Already exist";

            //ProductionOperationWorkerEntity = _mapper.Map<ProductionOperationWorker>(dto);
            await _productionOperationWorkerRepository.UpdateAsync(ProductionOperationWorkerEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0 ? "": "Something went wrong";

        }
        public async Task<string> Update(List<ProductionWorkerEditDto> list)
        {
            list.ForEach(item =>
            {
                var updateObj = _productionOperationWorkerRepository.Get(x => x.ProductionOperationId == item.ProductionOperationId && x.WorkerId == item.WorkerId);
                updateObj.Bind = item.Bind;
                updateObj.Description = item.Description;
                _productionOperationWorkerRepository.Update(updateObj);
            });
            var result = await _uow.SaveChangeAsync();
            return result > 0 ? "" : "Something went wrong";

        }
        #endregion Public Methods
    }
}
