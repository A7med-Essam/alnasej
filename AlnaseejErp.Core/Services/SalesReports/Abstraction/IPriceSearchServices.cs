using AlnaseejErp.Domain.DTOs.ProductionManagement;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment.CashTrans;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.SalesReports.Abstraction
{
    public interface IPriceSearchServices
    {
        
        Task<SearchItemDto> GetPriceByItem(int ID);
        Task<SearchTatreezeDto> GetPriceByTatreezeOptions(int ID);
        Task<SearchThobeModelDto> GetPriceByThobeModel(int ID);
        Task<SearchItembyAccessorynoDto> GetPriceByAccessoryno(int ID);



    }
}
