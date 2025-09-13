using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.MainSystem;

namespace AlnaseejErp.Core.Repositories.MainSystem
{
    public class CustomerRepository : Repository<TblCustomer>, ICustomerRepository
    {
        public CustomerRepository(DbContext dbContext) : base(dbContext)
        {

        }
    }
}
