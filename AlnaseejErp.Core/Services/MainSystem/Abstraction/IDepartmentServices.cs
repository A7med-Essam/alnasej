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
   public  interface IDepartmentServices
    {
        Task<PaginationObject<SP_HrDepartmentsDto >> GetAllDepartments(int pageId, int take);
        Task<bool> CreateDepartment(DepartmentDto departmentDto);
        Task<bool> UpdateDepartment(DepartmentDto departmentDto);
        Task<bool> DeleteDepartment(int id);
        Task<DepartmentDto> GetDepartmentById(int id);


    }
}
