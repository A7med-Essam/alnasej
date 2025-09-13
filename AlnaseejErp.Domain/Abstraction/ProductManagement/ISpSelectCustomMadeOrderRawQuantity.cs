using AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.Abstraction.ProductManagement
{
    public interface ISpSelectCustomMadeOrderRawQuantity
    {
        List<CustomeMadeBomDto> GetCustomMadeBom(int salesOrderID, int? branchID, int? storeID, int? subStoreID);
    }
}
