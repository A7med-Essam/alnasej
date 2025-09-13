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
    public interface ISP_tblTransOutHDR_BranchFabricConsumptionRepository
    {

        IEnumerable<SP_tblTransOutHDR_BranchFabricConsumptionDto> GetBranchFabricConsumption( Int32 BranchID, Int32 StoreID , DateTime DateFrom, DateTime DateTo);
    }
}
