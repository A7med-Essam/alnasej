using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.ProductionManagement;

namespace AlnaseejErp.Core.Services.ProductionManagment.Abstraction
{
    public interface IPrintProductionOrderServices
    {
        PaginationObject<SP_GetNewProductionDto> GetNewProductionOrders(int pageNum, int pageSize);
        Task<bool> ChangeSize(int transOutHdrID);
        Task<bool> Print(int transOutHdrID);
        Task<bool> CancelPrint(int transOutHdrID);
        ShowSizeDto ShowSize(long fId);
        Task<bool> ExportProductionOrderXML(AutoCuttingModelDto autoCuttingModel);
    }
}
