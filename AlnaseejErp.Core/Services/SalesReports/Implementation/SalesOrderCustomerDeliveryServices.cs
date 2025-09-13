
using AlnaseejErp.Core.Services.SalesReports.Abstraction;

using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder.Reports;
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
    public class SalesOrderCustomerDeliveryServices : ISalesOrderCustomerDeliveryServices
    {
        
        private readonly ISP_tblTransOutHDR_CustomerDeliveryRepository _sP_TblTransOutHDR_CustomerDeliveryRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        

        public SalesOrderCustomerDeliveryServices(IMapper mapper, IUnitOfWork uow , ISP_tblTransOutHDR_CustomerDeliveryRepository sP_TblTransOutHDR_CustomerDeliveryRepository)
        {
            _sP_TblTransOutHDR_CustomerDeliveryRepository = sP_TblTransOutHDR_CustomerDeliveryRepository;
            _mapper = mapper;
            _uow = uow;
            
        }

        public PaginationObject<SP_tblTransOutHDR_CustomerDeliveryDto> GetSalesOrderCustomerDelivery(CustomerDeliveryReportDto customerDeliveryReportDto, int pageNum, int pageSize)
        {
            var res = _sP_TblTransOutHDR_CustomerDeliveryRepository.SalesOrderCustomerDelivery(customerDeliveryReportDto).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);
        }
    }
}