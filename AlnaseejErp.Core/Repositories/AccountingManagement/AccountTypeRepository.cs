using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;
namespace AlnaseejErp.Core.Repositories.AccountingManagement
{
   public class AccountTypeRepository:Repository<AccountType>,IAccountTypeRepository
    {
        public AccountTypeRepository(DbContext context):base(context)
        {

        }
    }
}
