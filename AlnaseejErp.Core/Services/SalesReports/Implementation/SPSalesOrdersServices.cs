using AlnaseejErp.Core.Repositories.ProductManagement;
using AlnaseejErp.Core.Repositories.SalesManagment;
using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Core.Services.SalesReports.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.ProductionManagement;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment.CashTrans;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Helpers.DateTimeOperation;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.SalesReports.Implementation
{
    public class SPSalesOrdersServices : ISPSalesOrderServices
    {
        
        private readonly ISP_tblTransOutHDR_SalesOrderRepository _ISP_tblTransOutHDR_SalesOrderRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        

        public SPSalesOrdersServices(IMapper mapper, IUnitOfWork uow, ISP_tblTransOutHDR_SalesOrderRepository SP_tblTransOutHDR_SalesOrderRepository)
        {
            _ISP_tblTransOutHDR_SalesOrderRepository = SP_tblTransOutHDR_SalesOrderRepository;
            _mapper = mapper;
            _uow = uow;
            
        }

      
        

        public PaginationObject<SP_tblTransOutHDR_SalesOrderDto> GetSalesOrders(int BranchId, DateTime DateFrom, DateTime DateTo, int pageNum, int pageSize)
        {
            return _ISP_tblTransOutHDR_SalesOrderRepository.GetSalesOrders(BranchId, DateTo, DateFrom);
        }
    }

       

        
    
}

