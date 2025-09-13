using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System;
using AlnaseejErp.Domain.DTOs.SP;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductionManagment.Abstraction
{
    public interface IRecieveProductionOrderServices
    {
        PaginationObject<SP_GetmanOrderHdr_SelectToDeliverDto> GetReceiveProductionOrder(int BranchId, int pageNum, int pageSize);
    }
}
