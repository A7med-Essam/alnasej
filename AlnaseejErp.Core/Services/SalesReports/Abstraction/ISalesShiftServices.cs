using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;

namespace AlnaseejErp.Core.Services.SalesReports.Abstraction
{
    public interface ISalesShiftServices
    {
        sp_shift_Dto GetSalesShift(DateTime DateFrom, DateTime DateTo, Int32 BranchID, int pageNum, int pageSize);


    }
}
