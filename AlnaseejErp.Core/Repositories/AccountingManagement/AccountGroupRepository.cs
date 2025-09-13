using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Shared.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace AlnaseejErp.Core.Repositories.AccountingManagement
{
   public class AccountGroupRepository: Repository<AccountGroup>, IAccountGroupRepository
    {
        public AccountGroupRepository(DbContext context) : base(context)
        {

        }
    }
}
