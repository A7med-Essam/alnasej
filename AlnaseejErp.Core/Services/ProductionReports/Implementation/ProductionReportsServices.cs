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

namespace AlnaseejErp.Core.Services.ProductionManagment.Implementation
{
    public class ProductionReportsServices : IProductionReportsServices
    {
        private readonly ISPProductionReportsRepository _SpproductionReportsRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;

        public ProductionReportsServices(ISPProductionReportsRepository sPProductionReportsRepository,IMapper mapper, IUnitOfWork uow)
        {
            _SpproductionReportsRepository = sPProductionReportsRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public PaginationObject<Sp_ProductionWorkerSearchDto> GetproductionWorkerByCatId(int workerCatId, int pageNum, int pageSize)
        {
            var res = _SpproductionReportsRepository.GetProductionworkerByCatId(workerCatId).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);

        }

        public PaginationObject<Sp_ProductionWorkerOrderDto> GetProductionworkerOrder(int workerId, int pageNum, int pageSize, DateTime Datefrom, DateTime Dateto)
        {
            var res = _SpproductionReportsRepository.GetProductionworkerOrder(workerId ,Datefrom ,Dateto).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);

        }

        public PaginationObject<Sp_ProductionOrderCostDto> GetProductionWorkerOrderCost(int BranchId, int pageNum, int pageSize, DateTime Datefrom, DateTime Dateto, bool CustomerDelivery)
        {
            var res = _SpproductionReportsRepository.GetProductionWorkerOrderCost(BranchId, Datefrom, Dateto, CustomerDelivery).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);

        }

        public PaginationObject<Sp_ProductionWorkerOrderTotalDto> GetProductionWorkerOrderTotal(int workerId, int pageNum, int pageSize, DateTime Datefrom, DateTime Dateto, decimal WorkerPieceCost)
        {
            var res = _SpproductionReportsRepository.GetProductionWorkerOrderTotal(workerId, Datefrom, Dateto, WorkerPieceCost).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);

        }
    }
}
