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
    public class FabricSalesServices : IFabricSalesServices
    {
        
        private readonly ISP_tblTransOutHDR_FabricSalesRepository _sP_TblTransOutHDR_FabricSalesRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        

        public FabricSalesServices(IMapper mapper, IUnitOfWork uow , ISP_tblTransOutHDR_FabricSalesRepository sP_TblTransOutHDR_FabricSalesRepository)
        {
            _sP_TblTransOutHDR_FabricSalesRepository = sP_TblTransOutHDR_FabricSalesRepository;
            _mapper = mapper;
            _uow = uow;
            
        }
        public PaginationObject<SP_tblTransOutHDR_FabricSalesDto> GetFabricSalesOrder(DateTime DateFrom, DateTime DateTo, int BranchID, int UserID, bool CustomerDelivery, int pageNum, int pageSize)
        {
            var res= _sP_TblTransOutHDR_FabricSalesRepository.GetFabricSalesOrders(DateFrom, DateTo, BranchID, UserID, CustomerDelivery);
            return Shared.Helpers.PaginationHelper.Create(res.AsQueryable(), pageNum, pageSize);

        }


    }

       

        
    
}

