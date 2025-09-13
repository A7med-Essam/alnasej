
using AlnaseejErp.Core.Services.SalesReports.Abstraction;

using AlnaseejErp.Domain.Abstraction.SalesManagment;

using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Helpers.DateTimeOperation;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System;
using System.Linq;

namespace AlnaseejErp.Core.Services.SalesReports.Implementation
{
    public class SalesStatisticsServices : ISalesStatisticsServices
    {    
        private readonly ISP_SalesStatisticsRepository _sP_SalesStatisticsRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;    
        public SalesStatisticsServices(IMapper mapper, IUnitOfWork uow , ISP_SalesStatisticsRepository sP_SalesStatisticsRepository)
        {
            _sP_SalesStatisticsRepository = sP_SalesStatisticsRepository;
            _mapper = mapper;
            _uow = uow;       
        }
     
        public PaginationObject<SP_SalesStatisticsDto> GetSalesstatistics(DateTime DateFrom, DateTime DateTo, string BranchID, int pageNum, int pageSize)
        {
            var res =_sP_SalesStatisticsRepository.SalesStatistics(DateFrom, DateTo, BranchID).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);
        }
    }  
}