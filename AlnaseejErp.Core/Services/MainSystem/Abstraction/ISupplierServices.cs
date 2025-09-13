using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.Services.MainSystem.Abstraction
{
   public  interface ISupplierServices
    {
        Task<PaginationObject<SP_GetTblSuppliersDto >> GetAllSuppliers(int pageId, int take);
        Task<bool> CreateSupplier(SupplierDto departmentDto);
        Task<bool> UpdateSupplier(SupplierDto departmentDto);
        Task<bool> DeleteSupplier(int id);
        Task<SupplierDto> GetSupplierById(int id);


    }
}
