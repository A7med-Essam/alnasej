using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.Abstraction.SalesManagment
{
    public interface ISP_tblTransOutHDR_SalesOrderRepository
    {
        PaginationObject<SP_tblTransOutHDR_SalesOrderDto> GetSalesOrders(int BranchID,DateTime DateFrom, DateTime DateTo);
    }
}
