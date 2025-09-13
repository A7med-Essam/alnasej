using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.MainSystem
{
  public  class EmployeeRepository : Repository<TblEmployee>, IEmployeeRepository
    {
        private readonly ERP_TestContext _context;
        public EmployeeRepository(ERP_TestContext erpcontext,DbContext context) : base(context)
        {
            _context = erpcontext;
        }
        //public List<TblEmployee> GetAllEmployeesBytID(int catId)
        //{
        //    var result = from employe in _context.TblEmployees
        //                 join prodworker in _context.ProductionWorkers
        //                 on employe.FId equals prodworker.WorkerCategoryId
        //                 join productionworkercat in _context.ProductionWorkerCategories
        //                // on productionworkercat.Id equals prodworker.WorkerCategoryId
        //                 select new TblEmployee
        //                 {
        //                     FName = employe.FName,
        //                     FNameA = employe.FNameA,
        //                     FId = employe.FId
        //                 };
        //    //result=result.Include(e=>e.worker)
        //    //join productionworkercat in _context.ProductionWorkerCategories
        //    //on productionworkercat 
        //    return result.ToList();

        //}
    }
}
