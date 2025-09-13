using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.Abstraction.SalesManagment
{
    public interface ISP_tblTransOutHDR_DetailsCostRepository
    {

        IEnumerable<SP_tblTransOutHDR_DetailsCostDto> GetSalesOrderDetailCost(DateTime DateFrom, DateTime DateTo, Int32 BranchID ,Int32 UserId, bool customerDelivery);
    }
}
