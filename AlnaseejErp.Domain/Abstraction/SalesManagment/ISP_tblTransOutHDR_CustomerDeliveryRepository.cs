using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder.Reports;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;

namespace AlnaseejErp.Domain.Abstraction.SalesManagment
{
    public interface ISP_tblTransOutHDR_CustomerDeliveryRepository
    {
        IEnumerable<SP_tblTransOutHDR_CustomerDeliveryDto> SalesOrderCustomerDelivery(CustomerDeliveryReportDto customerDeliveryReportDto);        
    }
}
