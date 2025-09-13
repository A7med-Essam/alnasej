using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
namespace AlnaseejErp.Domain.Abstraction.AccountingManagement
{
    public interface IAccountCloseTypeRepository: IRepository<AccountCloseType>
    {
    }
}
