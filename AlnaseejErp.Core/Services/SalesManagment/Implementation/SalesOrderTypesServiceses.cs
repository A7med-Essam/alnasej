using System;
using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AutoMapper.QueryableExtensions;

namespace AlnaseejErp.Core.Services.SalesManagement.Implementation
{
    public class SalesOrderTypesServiceses : ISalesOrderTypesServices
    {
        private readonly ISalesOrderTypesRepository _salesOrderTypesRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public SalesOrderTypesServiceses(ISalesOrderTypesRepository salesOrderTypesRepository, IMapper mapper, IUnitOfWork uow)
        {
            _salesOrderTypesRepository = salesOrderTypesRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<PaginationObject<SalesOrderTypesDto>> GetAllSalesOrderType(int pageNum , int pageSize)
        {
            var OrderTypesList = (await _salesOrderTypesRepository.GetAllAsync()).OrderByDescending(x=>x.TypeId)
                .ProjectTo<SalesOrderTypesDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(OrderTypesList, pageNum, pageSize);

        }

        public async Task<bool> CreateSalesOrderTypes(SalesOrderTypesDto salesOrderTypesDto)
        {
            try
            {
                var SalesOrderTypes = _mapper.Map<ManOrderType>(salesOrderTypesDto);
                await _salesOrderTypesRepository.AddAsync(SalesOrderTypes);
                return await _uow.SaveChangeAsync() > 0;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
    
        }

        public async Task<bool> UpdateSalesOrderTypes(SalesOrderTypesDto salesOrderTypesDto)
        {
            var SalesOrderTypesEntity = await _salesOrderTypesRepository.GetAsync(u => u.TypeId == salesOrderTypesDto.TypeId );
            if (SalesOrderTypesEntity == null)
                return false;

            SalesOrderTypesEntity = _mapper.Map<ManOrderType>(salesOrderTypesDto);
            await _salesOrderTypesRepository.UpdateAsync(SalesOrderTypesEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<SalesOrderTypesDto> GetSalesOrderTypeById(int salesOrederTypeId)
        {
            var OrderType = await _salesOrderTypesRepository.GetAsync(s=>s.TypeId==salesOrederTypeId);
            if (OrderType == null)
                return null;
            return _mapper.Map<SalesOrderTypesDto>(OrderType);
           
        }
    }
}
