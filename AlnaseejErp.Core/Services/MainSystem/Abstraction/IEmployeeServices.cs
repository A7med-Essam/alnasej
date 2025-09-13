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
  public  interface IEmployeeServices
    {
        Task<PaginationObject<SP_GetTblEmployeesDto>> GetAllEmployees(int pageId, int take);
        Task<bool> CreateEmployee(EmployeeDto employeeDto);
        Task<bool> UpdateEmployee(EmployeeDto employeeDto);
        Task<bool> DeleteEmployee(int id);
        Task<EmployeeDto> GetEmployeeById(int id);

    }
}
