using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders;
using System.Threading.Tasks;
using System.Collections.Generic;
using AlnaseejErp.Domain.DTOs.SP.ProductionManagement;

namespace AlnaseejErp.Core.Services.ProductionManagment.Abstraction
{
    public interface IManOrderReceiveServices
    {
        Task<bool> AddReceiveOrderDelivery(ManorderHdrReceiveDto ManorderHdrReceiveDto, string DeliveryName,bool Checked,int HdrId );
        Task<bool> UpdateReceiveOrder(ManorderHdrUpdateReceiveDto manorderHdrUpdateReceiveDto);
        Task< PaginationObject<ManorderHdrReceiveDto>> GetAllmanOrderHdrReceive( int pageNum, int pageSize);
        Task<ManorderHdrReceiveDto> getManOrderRecieveByHdrId(int HdrId);
        Task<PrintManOrderReceiveDto> GetManOrderRecieveByDeliveryId(int deliverID, int currentUserId);
        Task<List<SP_ManOrderRecieveDto>> GetManOrdersRecieve(int branchID);
        Task<bool> ReceiveOrderWithDeliverName(ManorderHdrUpdateReceiveDto manorderHdrUpdateReceiveDto);
        Task<bool> ReceiveOrder(int userID, int branchID, int customerID, int manOrderTypeID, int salesOrderID, int receivedID);
    }
}