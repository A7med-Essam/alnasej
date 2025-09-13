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
    public class SelectEmbrodiryServices : ISelectEmbrodiryServices
    {
        
        private readonly ISp_tblTransOutDTL_SelectEmbroideryRepository _ISp_tblTransOutDTL_SelectEmbroideryRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        

        public SelectEmbrodiryServices(IMapper mapper, IUnitOfWork uow , ISp_tblTransOutDTL_SelectEmbroideryRepository sp_TblTransOutDTL_SelectEmbroideryRepository)
        {
            _ISp_tblTransOutDTL_SelectEmbroideryRepository = sp_TblTransOutDTL_SelectEmbroideryRepository;
            _mapper = mapper;
            _uow = uow;
            
        }

       


        public PaginationObject<Sp_tblTransOutDTL_SelectEmbroideryDto> GetEmbrodiry(int branchID, int UserID, DateTime DateTo, DateTime DateFrom, int pageNum, int pageSize)
        {
            var res = _ISp_tblTransOutDTL_SelectEmbroideryRepository.SelectEmbroidery(branchID, UserID,DateTo,DateFrom).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);
        }
    }

       

        
    
}

