using AlnaseejErp.Domain.DTOs.SalesManagment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.SalesManagment.Abstraction
{
    public interface ISizeManUpdateServices
    {
        Task<SizeManUpdateDto> GetSalesOrderSizes(long SalesOrderId);
        Task<SizeManUpdateDto> UpdateSalesOrderSizes(SizeManUpdateDto sizeManUpdateDto);
    }
}
