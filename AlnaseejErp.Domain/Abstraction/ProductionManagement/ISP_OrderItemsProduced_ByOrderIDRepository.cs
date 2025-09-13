using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System.Collections.Generic;

namespace AlnaseejErp.Domain.Abstraction.ProductionManagement
{
    public interface ISP_OrderItemsProduced_ByOrderIDRepository
    {
        List<SP_OrderItemsProduced_ByOrderIDDTO> GetOrderItemsProductByOrderID(int orderID);
    }
}
