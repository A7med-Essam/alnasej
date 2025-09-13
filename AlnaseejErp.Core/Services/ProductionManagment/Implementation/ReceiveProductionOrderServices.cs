using AlnaseejErp.Core.Services.ProductionManagment.Abstraction;
using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.SP;
using System.Linq;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Core.Services.InventoryManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Abstraction.Administration;

namespace AlnaseejErp.Core.Services.ProductionManagment.Implementation
{
    public class ReceiveProductionOrderServices : IRecieveProductionOrderServices
    {
        private readonly ISPReceiveProductionOrdersRepository _sPReceiveProductionOrdersRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;

        public ReceiveProductionOrderServices(ISPReceiveProductionOrdersRepository sPReceiveProductionOrdersRepository,
            IMapper mapper, 
            IUnitOfWork uow)
        {
            _sPReceiveProductionOrdersRepository = sPReceiveProductionOrdersRepository;
            _mapper = mapper;
            _uow = uow;
        }
       
        public PaginationObject<SP_GetmanOrderHdr_SelectToDeliverDto> GetReceiveProductionOrder(int BranchId, int pageNum, int pageSize)
        {
            var res = _sPReceiveProductionOrdersRepository.GetRecieveProductioOrdersByBranchId(BranchId);
            return Shared.Helpers.PaginationHelper.Create(res.AsQueryable(), pageNum, pageSize);
        }
    }
}
