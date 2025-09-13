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
    public class BranchFabricConsumptionServices : IBranchFabricConsumptionServices
    {
        
        private readonly ISP_tblTransOutHDR_BranchFabricConsumptionRepository _sP_TblTransOutHDR_BranchFabricConsumptionRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        

        public BranchFabricConsumptionServices(IMapper mapper, IUnitOfWork uow , ISP_tblTransOutHDR_BranchFabricConsumptionRepository sP_TblTransOutHDR_BranchFabricConsumptionRepository)
        {
            _sP_TblTransOutHDR_BranchFabricConsumptionRepository = sP_TblTransOutHDR_BranchFabricConsumptionRepository;
            _mapper = mapper;
            _uow = uow;
            
        }
        public PaginationObject<SP_tblTransOutHDR_BranchFabricConsumptionDto> GetBranchFabricConsumption(Int32 BranchID, Int32 StoreID, DateTime DateFrom, DateTime DateTo, int pageNum, int pageSize)
        {
            var res = _sP_TblTransOutHDR_BranchFabricConsumptionRepository.GetBranchFabricConsumption( BranchID, StoreID,DateFrom, DateTo).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);

        }


    }

       

        
    
}

