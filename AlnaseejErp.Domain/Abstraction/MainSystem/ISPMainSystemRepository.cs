using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Domain.Abstraction.MainSystem
{
    public interface ISPMainSystemRepository
    {
        Task<PaginationObject<SP_HrDepartmentsDto>> GetAllDepartments(int pageId, int take);
        Task<PaginationObject<SP_GetTblStoresDto>> GetAllStores(int pageId, int take);
        Task<PaginationObject<SP_GetTblSuppliersDto>> GetAllSuppliers(int pageId, int take);
        Task<PaginationObject<SP_GetTblEmployeesDto>> GetAllEmployees(int pageId, int take);
        Task<int> getmaxcustId(int StoreId);
        Task<SP_UserSettingsDto> GetBranchStoreSettingByBranchID(int branchID);
    }
}