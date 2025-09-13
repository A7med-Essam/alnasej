using AlnaseejErp.Shared.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Entities;

namespace AlnaseejErp.Domain.Abstraction.Administration
{

    public interface IUserBranchesRepository: IRepository<UserBranch>
    {
    }
}
