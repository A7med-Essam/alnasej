using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder.Reports;

namespace AlnaseejErp.Core.Services.SalesReports.Abstraction
{
    public interface ISalesOrderCustomerDeliveryServices
    {
        PaginationObject<SP_tblTransOutHDR_CustomerDeliveryDto> GetSalesOrderCustomerDelivery(CustomerDeliveryReportDto customerDeliveryReportDto, int pageNum, int pageSize);
    }
}
