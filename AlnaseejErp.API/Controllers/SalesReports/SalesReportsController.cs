using AlnaseejErp.Core.Services.ProductionManagment.Abstraction;
using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using AlnaseejErp.Domain.DTOs.SP;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Core.Services.SalesReports.Abstraction;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder.Reports;

namespace AlnaseejErp.API.Controllers.SalesReports
{
    [Route("api/SalesReports/[controller]")]
    [ApiController]
    public class SalesReportsController : AlnaseejErpController
    {
        private readonly ISPSalesOrderServices _ISPSalesOrderServices;
        private readonly ISelectEmbrodiryServices _selectEmbrodiryServices;
        private readonly ISalesShiftServices _salesShiftServices;
        private readonly IPriceSearchServices _priceSearchServices;
        private readonly ISalesOrderInvoiceServices _salesOrderInvoiceServices;
        private readonly ISalesOrderDetailCostServices _salesOrderDetailCostServices;
        private readonly IModelSalesServices _modelsalesservices;
        private readonly IFabricSalesServices _fabricSalesServices;
        private readonly ISalesManCommissionServices _salesManCommissionServices;
        private readonly ISalesManSummaryServices _salesManSummaryServices;
        private readonly IBranchFabricConsumptionServices _branchFabricConsumptionServices;
        private readonly IRequestChangeSizeServices _requestChangeSizeServices;
        private readonly ICustomerSummaryServices _customerSummaryServices;
        private readonly IGroupSummaryServices _groupsummaryServices;
        private readonly ISalesStatisticsServices _salesStatisticsServices;
        private readonly ISalesOrderCustomerDeliveryServices _salesOrderCustomerDeliveryServices;
        public SalesReportsController(ISalesOrderCustomerDeliveryServices salesOrderCustomerDeliveryServices,ISalesStatisticsServices salesstatistics, IGroupSummaryServices groupSummaryServices, ICustomerSummaryServices customerSummaryServices,IModelSalesServices modelSalesServices,IRequestChangeSizeServices requestChangeSizeServices, IBranchFabricConsumptionServices branchFabricConsumptionServices, ISalesManSummaryServices salesManSummaryServices, ISalesManCommissionServices salesManCommissionServices, IFabricSalesServices fabricSalesServices, ISPSalesOrderServices sPSalesOrderServices, ISalesOrderDetailCostServices salesOrderDetailCostServices, ISalesOrderInvoiceServices salesOrderInvoiceServices, IPriceSearchServices priceSearchServices, ISalesShiftServices salesShiftServices, ISelectEmbrodiryServices selectEmbrodiryServices)
        {
            _salesOrderCustomerDeliveryServices = salesOrderCustomerDeliveryServices;
            _salesStatisticsServices = salesstatistics;
            _groupsummaryServices = groupSummaryServices;
             _customerSummaryServices = customerSummaryServices;
            _requestChangeSizeServices = requestChangeSizeServices;
            _branchFabricConsumptionServices = branchFabricConsumptionServices;
            _ISPSalesOrderServices = sPSalesOrderServices;
            _selectEmbrodiryServices = selectEmbrodiryServices;
            _salesShiftServices = salesShiftServices;
            _priceSearchServices = priceSearchServices;
            _salesOrderInvoiceServices = salesOrderInvoiceServices;
            _salesOrderDetailCostServices = salesOrderDetailCostServices;
            _fabricSalesServices = fabricSalesServices;
            _modelsalesservices = modelSalesServices;
            _salesManCommissionServices = salesManCommissionServices;
            _salesManSummaryServices = salesManSummaryServices;
    }

        [HttpGet("GetSalesOrderReports")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_tblTransOutHDR_SalesOrderDto>>), 200)]
        public IActionResult GetSalesOrder(int BranchId,DateTime DateFrom, DateTime DateTo, int pageNum, int pageSize)
        {
            var result = _ISPSalesOrderServices.GetSalesOrders( BranchId, DateFrom, DateTo, pageNum, pageSize);
            return Success(result);
        }


        [HttpGet("GetEmbrodiry")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_tblTransOutDTL_SelectEmbroideryDto>>), 200)]
        public IActionResult GetEmbrodiry(int branchID, int UserID, DateTime DateTo, DateTime DateFrom, int pageNum, int pageSize)
        {
            var result = _selectEmbrodiryServices.GetEmbrodiry(branchID, UserID, DateTo, DateFrom, pageNum, pageSize);
            return Success(result);
        }
        [HttpGet("GetSalesShift")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_tblTransOutHDR_SelectSalesShiftDto>>), 200)]
        public IActionResult GetSalesShift(DateTime DateFrom, DateTime DateTo, Int32 BranchID, int pageNum, int pageSize)
        {
            var result = _salesShiftServices.GetSalesShift(DateTo, DateFrom, BranchID, pageNum, pageSize);
            return Success(result);
        }




        [HttpGet("GetPriceByItem")]
        [ProducesResponseType(typeof(GenericResponse<SearchItemDto>), 200)]
        public async Task<IActionResult> GetPriceByItem(int Id)
        {
            var result = await _priceSearchServices.GetPriceByItem(Id);
            return Success(result);
        }

        [HttpGet("GetPriceByTatreezeOptions")]
        [ProducesResponseType(typeof(GenericResponse<SearchTatreezeDto>), 200)]
        public async Task<IActionResult> GetPriceByTatreezeOptions(int Id)
        {
            var result = await _priceSearchServices.GetPriceByTatreezeOptions(Id);
            return Success(result);
        }

        [HttpGet("GetPriceByThobeModel")]
        [ProducesResponseType(typeof(GenericResponse<SearchThobeModelDto>), 200)]
        public async Task<IActionResult> GetPriceByThobeModel(int Id)
        {
            var result = await _priceSearchServices.GetPriceByThobeModel(Id);
            return Success(result);
        }

        [HttpGet("GetPriceByAccessoryno")]
        [ProducesResponseType(typeof(GenericResponse<SearchItembyAccessorynoDto>), 200)]
        public async Task<IActionResult> GetPriceByAccessoryno(int Id)
        {
            var result = await _priceSearchServices.GetPriceByAccessoryno(Id);
            return Success(result);
        }

        [HttpGet("GetSalesOrderInvoice")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_tblTransOutHdr_SalesOrderInvoiceDto>>), 200)]
        public IActionResult GetSalesOrderInvoice(DateTime DateTo, DateTime DateFrom, int pageNum, int pageSize)
        {
            var result = _salesOrderInvoiceServices.GetSalesOrderInvoice(DateFrom, DateTo, pageNum, pageSize);
            return Success(result);
        }
        [HttpGet("GetSalesOrderDetailCost")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_tblTransOutHDR_DetailsCostDto>>), 200)]
        public IActionResult GetSalesOrderDetailCost(DateTime DateFrom, DateTime DateTo, Int32 BranchID, Int32 UserId, bool CustomerDelivery, int pageNum, int pageSize)
        {
            var result = _salesOrderDetailCostServices.GetSalesOrderDetailCost(DateTo, DateFrom, BranchID, UserId, CustomerDelivery, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetModelSales")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_tblTransOutHDR_ModelSalesDto>>), 200)]
        public IActionResult GetModelSales(DateTime DateFrom, DateTime DateTo, int BranchID, int UserID, bool CustomerDelivery, int pageNum, int pageSize)
        {
            var result = _modelsalesservices.GetModelSalesOrder(DateFrom, DateTo, BranchID, UserID, CustomerDelivery, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetFabricSales")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_tblTransOutHDR_FabricSalesDto>>), 200)]
        public IActionResult GetFabricSales(DateTime DateFrom, DateTime DateTo, int BranchID, int UserID, bool CustomerDelivery, int pageNum, int pageSize)
        {
            var result = _fabricSalesServices.GetFabricSalesOrder(DateFrom, DateTo, BranchID, UserID, CustomerDelivery, pageNum, pageSize);
            return Success(result);
        }
        [HttpGet("GetSalesManCommission")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_tblTransOutHDR_SalesmanCommissionDto>>), 200)]
        public IActionResult GetsalesManCommision(DateTime DateFrom, DateTime DateTo, string BranchID, string UserID, bool CustomerDelivery, int pageNum, int pageSize)
        {
            var result = _salesManCommissionServices.GetSalesMancommission(DateFrom, DateTo, BranchID, UserID, CustomerDelivery, pageNum, pageSize);
            return Success(result);
        }
        

         [HttpGet("GetSalesManSummary")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_tblTransOutHDR_SalesmanCommissionDto>>), 200)]
        public IActionResult GetsalesManSummary(DateTime DateFrom, DateTime DateTo, bool CustomerDelivery, int pageNum, int pageSize)
        {
            var result = _salesManSummaryServices.GetSalesMansummary(DateFrom, DateTo, CustomerDelivery, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetBranchFabricConsumption")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_tblTransOutHDR_BranchFabricConsumptionDto>>), 200)]
        public IActionResult GetBranchFabricConsumption(Int32 BranchID, Int32 StoreID, DateTime DateFrom, DateTime DateTo, int pageNum, int pageSize)
        {
            var result = _branchFabricConsumptionServices.GetBranchFabricConsumption(BranchID ,StoreID,DateFrom, DateTo, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetRequestChangeSize")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_tblTransOutHDR_RequestedChangeSizeDto>>), 200)]
        public IActionResult GetRequestChangeSize(Int32 BranchID, Int32 UserId, int pageNum, int pageSize)
        {
            var result = _requestChangeSizeServices.GetRequestChangeSize(BranchID, UserId, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetCustomerSummary")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_tblTransOutHDR_CustomerSummaryDto>>), 200)]
        public IActionResult GetCustomerSummary(DateTime DateFrom, DateTime DateTo, int BranchID, bool Customer, int pageNum, int pageSize)
        {
            var result = _customerSummaryServices.GetCustomerSummary( DateFrom,DateTo,BranchID,Customer, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetGroupSummary")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_tblTransOutHDR_GroupSummaryDto>>), 200)]
        public IActionResult GetGroupSummary([FromQuery] GroupSummaryReportDto groupSummaryReportDto, int pageNum = 1, int pageSize = 10)
        {
            var result = _groupsummaryServices.GetGroupSummary(groupSummaryReportDto, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetSalesStatistics")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_SalesStatisticsDto>>), 200)]
        public IActionResult GetSalesStatistics(DateTime DateFrom, DateTime DateTo, string BranchID, int pageNum, int pageSize)
        {
            var result = _salesStatisticsServices.GetSalesstatistics(DateFrom, DateTo, BranchID, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetSalesOrderCustomerDelivery")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_tblTransOutHDR_CustomerDeliveryDto>>), 200)]
        public IActionResult GetSalesOrderCustomerDelivery([FromQuery] CustomerDeliveryReportDto customerDeliveryReportDto, int pageNum = 1, int pageSize = 10)
        {
            var result = _salesOrderCustomerDeliveryServices.GetSalesOrderCustomerDelivery(customerDeliveryReportDto, pageNum, pageSize);
            return Success(result);
        }
    }
}
