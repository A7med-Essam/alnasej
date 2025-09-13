using AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Domain.DTOs.SP.ProductionManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.Abstraction.ProductionManagement
{
    public interface ISPProductionManagementRepository
    {
        IEnumerable<SP_GetNewProductionDto> GetNewProductionOrders(int pageNum, int pageSize);
        List<BodyMeasurementFitType> GetAllBodyMeasurementFitTypes();
        List<ThobeLengthLevelType> ThobeLengthLevelTypes();
        SP_OrderInfoDto GetOrderInfo(long fId);
        List<SP_GetCustomerSizesBySalesOrderIdDto> GetCustomerSizesBySalesOrderId(long salesOrderId);
        List<SP_ManOrderRecieveDto> GetManOrderRecieves(int toBranchID, int storeFinish);
    }
}
