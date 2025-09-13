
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
    public class SalesManCommissionServices : ISalesManCommissionServices
    {
        
        private readonly ISP_tblTransOutHDR_SalesmanCommissionRepository _sP_TblTransOutHDR_SalesmanCommissionRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        

        public SalesManCommissionServices(IMapper mapper, IUnitOfWork uow , ISP_tblTransOutHDR_SalesmanCommissionRepository sP_TblTransOutHDR_SalesmanCommissionRepository)
        {
            _sP_TblTransOutHDR_SalesmanCommissionRepository = sP_TblTransOutHDR_SalesmanCommissionRepository;
            _mapper = mapper;
            _uow = uow;
            
        }
       

        public PaginationObject<SP_tblTransOutHDR_SalesmanCommissionDto> GetSalesMancommission(DateTime DateFrom, DateTime DateTo, string BranchID, string UserID, bool CustomerDelivery, int pageNum, int pageSize)
        {
            var res = _sP_TblTransOutHDR_SalesmanCommissionRepository.SalesmanCommission(DateFrom, DateTo, BranchID, UserID, CustomerDelivery).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);

        }
    }

       

        
    
}

