using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
    public class ManItemForProductionModelTypeDtlRepository : Repository<ManItemForProductionModelTypeDtl>, IManItemForProductionModelTypeDtlRepository
    {
        public ManItemForProductionModelTypeDtlRepository(DbContext context) : base(context)
        {
        }
    }
}
