using System.ComponentModel.DataAnnotations.Schema;
using AlnaseejErp.Domain.DTOs.Administration;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.GroupItemsReport;
using AlnaseejErp.Domain.DTOs.SP.InventoryCount;
using AlnaseejErp.Domain.DTOs.SP.InventoryReports;
using AlnaseejErp.Domain.DTOs.SP.ItemBalanceReport;
using AlnaseejErp.Domain.DTOs.SP.ItemMovementCardReport;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Domain.DTOs.SP.StockItemBalanceReport;
using AlnaseejErp.Domain.DTOs.SP.Users;
using AlnaseejErp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders;
using AlnaseejErp.Domain.DTOs.SP.ProductionManagement;

namespace AlnaseejErp.Domain.DTOs
{
    public partial class SpContext : DbContext
    {
        public SpContext() { }

        public SpContext(DbContextOptions<ERP_TestContext> options) : base(options) { }

        [NotMapped]
        public virtual DbSet<SP_HrDepartmentsDto> SpHrDepartmentsDtos { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_UserStoresDto> StoresDtos { get; set; }

        [NotMapped]
        public virtual DbSet<IntReturnDto> IntReturn { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_Tblpagesfield_SelectDto> PagesFieldsDtos { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_UserBranchesDto> BranchesDtos { get; set; }

        [NotMapped]
        public virtual DbSet<TblUsersBranchDto> TblUsersBranchDto { get; set; }

        [NotMapped]
        public virtual DbSet<EmbroideryPriceSettingsDto> EmbroideryPriceSettingsDto { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_UserCashDto> UserCashDtos { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_UserPrivilegeDto> UserPrivilegeDtos { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_UserPrivilegePageDto> UserPrivilegePageDtos { get; set; }
        [NotMapped]
        public virtual DbSet<Sp_UserDto> Sp_UserDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_GetTblStoresDto> SPStoresDto { get; set; }

        [NotMapped]
        public virtual DbSet<SP_GetTblSuppliersDto> SPSuppliersDto { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_fSubStoreCodeDto> Sp_FSubStoreCodeDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_GetTblEmployeesDto> SpEmployeesDto { get; set; }

        [NotMapped]
        public virtual DbSet<SP_ManItemForProductionHdrDto> ManItemForProductionHdrDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_ManItemForProductionDtlModelComponents> SP_ManItemForProductionDtlModelComponents { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_ShowInventoryCountDto> Sp_ShowInventoryCountDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_InventoryHdrDto> SP_InventoryHdrDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_TransferHdrDto> TransferHdrDtos { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_GroupItemsReportDto> Sp_GroupItemsReportDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_TransInHdrDto> SP_TransInHdrDtos { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_ItemBalanceReportDto> Sp_ItemBalanceReportDtos { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_StockItemBalanceReportDto> Sp_StockItemBalanceReportDtos { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_StockItemBalanceAndCostReportDto> Sp_StockItemBalanceAndCostReportDtos { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_ItemsReorderPointReportDto> Sp_ItemsReorderPointReportDtos { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_ItemMovementCardReportDto> Sp_ItemMovementCardReportDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_ItemCostRateReportDto> SP_ItemCostRateDtos { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_SupplierItemMovementReportDto> Sp_SupplierItemMovementReportDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_ItemsPurchasePriceRepportDto> SP_ItemsPurchasePriceRepportDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_ItemsSafetyPointReportDto> SP_ItemsSafetyPointReportDtos { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_StockItemMovementReportReportDto> Sp_StockItemMovementReportReportDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_UserSettingsDto> SP_UserSettingsDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_StoreItemDto> SP_StoreItemDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_TransReturnDto> SP_TransReturnDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_GetNewProductionDto> SP_GetNewProductionDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_SearchSalesOrdersDto> SP_SearchSalesOrdersDtos { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_ProductionWorkerSearchDto> Sp_ProductionWorkerSearchDtos { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_ProductionWorkerOrderDto> Sp_ProductionWorkerOrderDtos { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_ProductionWorkerOrderTotalDto> Sp_ProductionWorkerOrderTotalDtos { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_ProductionOrderCostDto> Sp_ProductionOrderCostDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_TransOutHdrDto> SP_TransOutHdrDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_GetOrderHdrDto> SP_GetOrderHdrDto { get; set; }

        [NotMapped]
        public virtual DbSet<SP_GetmanOrderHdr_SelectToDeliverDto> SP_GetmanOrderHdr_SelectToDeliverDtos { get; set; }
        
        [NotMapped]
        public virtual DbSet<ProductManagement.ProductionOrderWorkerDto> SP_ProductionWorkers_SelectByOrderIDDtos { get; set; }
        [NotMapped]
        public virtual DbSet<SP_OrderItemsProduced_ByOrderIDDTO> SP_OrderItemsProduced_ByOrderIDDTOs { get; set; }


        [NotMapped]
        public virtual DbSet<Sp_tblTransOutDTL_SelectEmbroideryDto> Sp_tblTransOutDTL_SelectEmbroideryDtos { get; set; }

        [NotMapped]
        public virtual DbSet<Sp_tblTransOutHdr_SalesOrderInvoiceDto> Sp_tblTransOutHdr_SalesOrderInvoiceDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_tblTransOutHDR_ModelSalesDto> SP_tblTransOutHDR_ModelSalesDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_tblTransOutHDR_FabricSalesDto> SP_tblTransOutHDR_FabricSalesDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_tblTransOutHDR_SelectSalesShiftDto> SP_tblTransOutHDR_SelectSalesShiftDtos { get; set; }

        [NotMapped]
        public virtual DbSet<ProductionManagement.ProductionOrders.CustomeMadeBomDto> CustomeMadeBomDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_tblTransOutHDR_DetailsCostDto> SP_tblTransOutHDR_DetailsCostDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_tblTransOutHDR_SalesmanCommissionDto> SP_tblTransOutHDR_SalesmanCommissionDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_tblTransOutHDR_SalesManSummaryDto> SP_tblTransOutHDR_SalesManSummaryDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_tblTransOutHDR_BranchFabricConsumptionDto> SP_tblTransOutHDR_BranchFabricConsumptionDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_tblTransOutHDR_RequestedChangeSizeDto> SP_tblTransOutHDR_RequestedChangeSizeDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_tblTransOutHDR_CustomerSummaryDto> SP_tblTransOutHDR_CustomerSummaryDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_tblTransOutHDR_GroupSummaryDto> SP_tblTransOutHDR_GroupSummaryDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_SalesStatisticsDto> SP_SalesStatisticsDtos { get; set; }

        [NotMapped]

        public virtual DbSet<SP_tblTransOutHDR_SalesOrderDto> SP_tblTransOutHDR_SalesOrderDtos { get; set; }

        [NotMapped]
        public virtual DbSet<SP_tblTransOutHDR_CustomerDeliveryDto> SP_tblTransOutHDR_CustomerDeliveryDtos { get; set; }
        [NotMapped]
        public virtual DbSet<SP_GetCustomerSizesBySalesOrderIdDto> SP_GetCustomerSizesBySalesOrderIdDtos { get; set; }
        [NotMapped]
        public virtual DbSet<SP_OrderInfoDto> SP_OrderInfoDtos { get; set; }
        [NotMapped]
        public virtual DbSet<SP_ManOrderRecieveDto> SP_ManOrderRecieveDtos { get; set; }
    }
}