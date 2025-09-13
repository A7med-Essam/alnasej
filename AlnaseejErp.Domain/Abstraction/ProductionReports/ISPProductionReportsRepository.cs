using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.Abstraction.ProductionManagement
{
    public interface ISPProductionReportsRepository
    {
        IEnumerable<Sp_ProductionWorkerSearchDto> GetProductionworkerByCatId(int CatId);
        IEnumerable<Sp_ProductionWorkerOrderDto> GetProductionworkerOrder(int WorkrerId ,DateTime Datefrom,DateTime Dateto);
        IEnumerable<Sp_ProductionWorkerOrderTotalDto> GetProductionWorkerOrderTotal(int WorkrerId, DateTime Datefrom, DateTime Dateto, Decimal WorkerPieceCost);
        IEnumerable<Sp_ProductionOrderCostDto> GetProductionWorkerOrderCost(int BranchId, DateTime Datefrom, DateTime Dateto, bool CustomerDelivery);

    }
}
