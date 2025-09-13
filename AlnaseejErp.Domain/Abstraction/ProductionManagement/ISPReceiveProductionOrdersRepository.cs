using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System.Collections.Generic;

namespace AlnaseejErp.Domain.Abstraction.ProductionManagement
{
    public interface ISPReceiveProductionOrdersRepository
    {
        IEnumerable<SP_GetmanOrderHdr_SelectToDeliverDto> GetRecieveProductioOrdersByBranchId(int BranchId);
        
    }
}
