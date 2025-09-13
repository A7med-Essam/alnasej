using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.Administration
{
    public class TblPagesFieldRepository : Repository<Tblpagesfield>, ITblPagesFieldRepository
    {
        public TblPagesFieldRepository(DbContext context) : base(context)
        {
        }
    }
}
