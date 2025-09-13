using AlnaseejErp.Shared.UnitOfWork;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.MainSystem
{
   public class DepartmentRepository : Repository<HrDepartment>, IDepartmentRepository
   {
       public DepartmentRepository(DbContext context) : base(context)
       {
       }
    }
}
