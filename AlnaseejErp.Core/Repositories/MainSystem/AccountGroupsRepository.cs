using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Repositories.MainSystem
{
    public class AccountGroupsRepository : Repository<AccountGroup>, IAccountGroupsRepository
    {
        public AccountGroupsRepository(DbContext dbContext) : base(dbContext)
        {

        }
    }
}
