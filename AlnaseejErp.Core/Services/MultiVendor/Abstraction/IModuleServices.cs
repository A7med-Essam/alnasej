using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.MultiVendor;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.Services.MultiVendor.Abstraction
{
   public interface IModuleServices
    {
        Task<List<ModuleDto>> GetAllModules();
        Task<List<CommonSimpleDTO>> GetListOfValues();
    }
}
