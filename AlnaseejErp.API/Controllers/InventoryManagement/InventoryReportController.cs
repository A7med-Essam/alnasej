using AlnaseejErp.Core.Services.InventoryManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.InventoryReport;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.DTOs.SP.GroupItemsReport;
using AlnaseejErp.Domain.DTOs.SP.InventoryReports;
using AlnaseejErp.Domain.DTOs.SP.ItemBalanceReport;
using AlnaseejErp.Domain.DTOs.SP.ItemMovementCardReport;
using AlnaseejErp.Domain.DTOs.SP.StockItemBalanceReport;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace AlnaseejErp.API.Controllers.InventoryManagement
{
    [Route("api/InventoryManagement/Report")]
    [Authorize]

    public class InventoryReportController : AlnaseejErpController
    {
        private readonly IInventoryReportServices _inventoryReportServices;
        public InventoryReportController(IInventoryReportServices inventoryReportServices)
        {
            _inventoryReportServices = inventoryReportServices;
        }

        [HttpGet("GroupItemsReport")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_GroupItemsReportDto>>), 200)]
        public IActionResult GetGroupItemsReport(int groupID, int pageNum = 1, int pageSize = 10)
        {
            var result = _inventoryReportServices.GetGroupItemsReport(groupID, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("ItemBalanceReport")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_ItemBalanceReportDto>>), 200)]
        public IActionResult GetItemBalanceReport(long itemID, int pageNum = 1, int pageSize = 10)
        {
            var result = _inventoryReportServices.GetItemBalanceReport(itemID, pageNum, pageSize);
            return Success(result);
        }
        [HttpGet("ItemCostRateReport")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_ItemCostRateReportDto>>), 200)]
        public IActionResult ItemCostRateReport(long itemId, int pageNum = 1, int pageSize = 10)
        {
            var result = _inventoryReportServices.ItemCostRateReport(itemId, pageNum, pageSize);
            return Success(result);
        }
        [HttpGet("StockItemBalanceReport")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_StockItemBalanceReportDto>>), 200)]
        public IActionResult GetStockItemsBalanceReport(long branchID, long storeID, long subStoreID, int pageNum = 1, int pageSize = 10)
        {
            var result = _inventoryReportServices.GetStockItemsBalanceReport(branchID, storeID, subStoreID, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("StockItemBalanceAndCostReport")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_StockItemBalanceAndCostReportDto>>), 200)]
        public IActionResult GetStockItemsBalanceAndCostReport(long branchID, long storeID, long subStoreID, int pageNum = 1, int pageSize = 10)
        {
            var result = _inventoryReportServices.GetStockItemsBalanceAndCostReport(branchID, storeID, subStoreID, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GroupItemBalanceReport")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_ItemBalanceReportDto>>), 200)]
        public IActionResult GetgrItemBalanceReport(long GroupID, int pageNum = 1, int pageSize = 10)
        {
            var result = _inventoryReportServices.GetGroupItemsBalanceReport(GroupID, pageNum, pageSize);
            return Success(result);
        }


        [HttpGet("ItemsReorderPointReport")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_StockItemBalanceAndCostReportDto>>), 200)]
        public IActionResult GetItemsReorderPointReport(int supplierID, int branchID, int storeID, int subStoreID, int pageNum = 1, int pageSize = 10)
        {
            var result = _inventoryReportServices.GetItemsReorderPointReport(supplierID, branchID, storeID, subStoreID, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("ItemMovementCardReport")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_ItemMovementCardReportDto>>), 200)]
        public IActionResult GetItemsMovementCardReport([Required] long itemID, DateTime dateFrom, DateTime dateTo, int pageNum = 1, int pageSize = 10)
        {
            var result = _inventoryReportServices.GetItemsMovementCardReport(itemID, dateFrom, dateTo, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("SupplierItemMovementReport")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_SupplierItemMovementReportDto>>), 200)]
        public IActionResult GetSupplierItemMovementReport([Required] int supplierID, int branchID, int StoreID, int SubStoreID, DateTime dateFrom, DateTime dateTo, int pageNum = 1, int pageSize = 10)
        {
            var result = _inventoryReportServices.GetSupplierItemMovementReport(supplierID, branchID, StoreID, SubStoreID, dateFrom, dateTo, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("ItemsPurchasePriceReport")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_ItemsPurchasePriceRepportDto>>), 200)]
        public IActionResult GetItemsPurchasePriceReport([Required] long itemID, int pageNum = 1, int pageSize = 10)
        {
            var result = _inventoryReportServices.GetItemsPurchasePriceReport(itemID, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("ItemsSafetyPointReport")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_ItemsSafetyPointReportDto>>), 200)]
        public IActionResult GetItemsSafetyPointReport([Required] int branchID, [Required] int storeID, int subStoreID, int pageNum = 1, int pageSize = 10)
        {
            var result = _inventoryReportServices.GetItemsSafetyPointReport(branchID, storeID, subStoreID, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("SearchItemsReport")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SearchItemsReportDto>>), 200)]
        public IActionResult SearchItemsReport(string itemID,string arabicName,string englishName, int pageNum = 1, int pageSize = 10)
        {
            var result = _inventoryReportServices.SearchItemsReport(itemID,arabicName,englishName, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("StockItemMovementReport")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_StockItemMovementReportReportDto>>), 200)]
        public IActionResult GetStockItemMovementReport(int branchID, int storeID, long subStoreID,DateTime fromDate,DateTime toDate, int pageNum = 1, int pageSize = 10)
        {
            var result = _inventoryReportServices.GetStockItemMovementReport(branchID, storeID, subStoreID,fromDate,toDate, pageNum, pageSize);
            return Success(result);
        }
    }
}
