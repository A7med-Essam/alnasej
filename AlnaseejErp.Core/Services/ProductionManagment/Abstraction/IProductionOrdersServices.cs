using AlnaseejErp.Domain.DTOs.ProductionManagement;
using AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductionManagment.Abstraction
{
    public interface IProductionOrdersServices
    {
        Task<PaginationObject<TransOutHdrDto>> SearchTransOut(SearchProductionOrderDto searchProductionOrderDto, int pageNum, int pageSize);
        Task<TransOutHdrDto> CreateProductionOrder(ProductionOrderDto productionOrderDto);
        Task<TransOutHdrDto> GetProductionOrderById(int productionOrderID);
        Task<bool> DeleteProductionOrder(int productionOrderID);
        PaginationObject<ProductionOrderRawMaterialDtlDto> GetProductionOrderRawMaterials(ProductionOrderRawMaterialSearchDto seachViewModel, int pageNum, int pageSize);
        PaginationObject<CloseProductionOrderDtlDto> GetCloseProductionOrders(CloseProductionOrderSearchDto seachViewModel, int pageNum, int pageSize);
        string SaveIssue(ProductionOrderSaveRawMaterialDto viewModel);
        string CloseProductionOrder(List<CloseProductionOrderDto> list , UserInfoDTO user);
        IEnumerable<CustomeMadeBomDto> GetCustomMadeBom(int productionOperationsTypeID, int salesOrderID);
        IEnumerable<ReadyMadeBomDto> GetReadyMadBom(int productionOperationsTypeID, int salesOrderID);
        List<ProductionOrderWorkerDto> GetProductionOrderWorkers(int orderID);
        void UpdateProductionOrderWorkers(List<ProductionWorkerOrderEditDto> workers);
        List<SP_OrderItemsProduced_ByOrderIDDTO> GetOrderItemsProductByOrderID(int orderID);
    }
}
