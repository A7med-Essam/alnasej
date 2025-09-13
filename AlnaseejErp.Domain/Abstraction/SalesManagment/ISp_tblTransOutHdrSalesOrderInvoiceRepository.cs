using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;

namespace AlnaseejErp.Domain.Abstraction.SalesManagment
{
    public interface ISp_tblTransOutHdrSalesOrderInvoiceRepository
    {
        IEnumerable<Sp_tblTransOutHdr_SalesOrderInvoiceDto> GetSalesOrerInvoice( DateTime DateTo, DateTime DateFrom);
        
    }
}
