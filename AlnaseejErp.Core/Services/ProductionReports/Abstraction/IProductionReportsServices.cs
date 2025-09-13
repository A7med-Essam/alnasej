using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System;
using AlnaseejErp.Domain.DTOs.SP;

namespace AlnaseejErp.Core.Services.ProductionManagment.Abstraction
{
    public interface IProductionReportsServices
    {
        PaginationObject<Sp_ProductionWorkerSearchDto> GetproductionWorkerByCatId(int workerCatId, int pageNum, int pageSize);
        PaginationObject<Sp_ProductionWorkerOrderDto> GetProductionworkerOrder(int workerId, int pageNum, int pageSize, DateTime Datefrom, DateTime Dateto);
        PaginationObject<Sp_ProductionWorkerOrderTotalDto> GetProductionWorkerOrderTotal(int workerId, int pageNum, int pageSize, DateTime Datefrom, DateTime Dateto ,Decimal WorkerPieceCost);
        PaginationObject<Sp_ProductionOrderCostDto> GetProductionWorkerOrderCost(int workerId, int pageNum, int pageSize, DateTime Datefrom, DateTime Dateto, bool CustomerDelivery);

    }
}
