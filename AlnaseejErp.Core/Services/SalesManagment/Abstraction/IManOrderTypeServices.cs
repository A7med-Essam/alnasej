using AlnaseejErp.Domain.DTOs.SalesManagment.ManOrderType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.SalesManagment.Abstraction
{
    public interface IManOrderTypeServices
    {
        Task<ManOrderTypeDto> GetManOrderTypeById(int typeId);
    }
}
