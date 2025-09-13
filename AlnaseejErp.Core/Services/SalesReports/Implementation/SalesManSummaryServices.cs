
using AlnaseejErp.Core.Repositories.SalesManagment;
using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Core.Services.SalesReports.Abstraction;

using AlnaseejErp.Domain.Abstraction.SalesManagment;

using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System;
using System.Linq;

namespace AlnaseejErp.Core.Services.SalesReports.Implementation
{
    public class SalesManSummaryServices : ISalesManSummaryServices
    {
        
        private readonly ISP_tblTransOutHDR_SalesManSummaryRepository _sP_TblTransOutHDR_SalesManSummaryRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        

        public SalesManSummaryServices(IMapper mapper, IUnitOfWork uow , ISP_tblTransOutHDR_SalesManSummaryRepository sP_TblTransOutHDR_SalesManSummaryRepository)
        {
            _sP_TblTransOutHDR_SalesManSummaryRepository = sP_TblTransOutHDR_SalesManSummaryRepository;
            _mapper = mapper;
            _uow = uow;
            
        }


        public PaginationObject<SP_tblTransOutHDR_SalesManSummaryDto> GetSalesMansummary(DateTime DateFrom, DateTime DateTo, bool CustomerDelivery, int pageNum, int pageSize)
        {
            var res = _sP_TblTransOutHDR_SalesManSummaryRepository.SalesmanSummary(DateFrom, DateTo, CustomerDelivery).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);
        }
    }

       

        
    
}

