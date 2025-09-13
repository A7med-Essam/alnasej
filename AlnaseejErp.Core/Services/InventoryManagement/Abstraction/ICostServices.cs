using AlnaseejErp.Domain.DTOs.InventoryManagement.Cost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.InventoryManagement.Abstraction
{
    public interface ICostServices
    {
        Task<float> GetCostRateByItemID(long itemID);
    }
}
