using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
 
        public class UnitsConversionRepository : Repository<UnitsConversion>, IUnitsConversionRepository
        {
            public UnitsConversionRepository(DbContext context) : base(context)
            {

            }
        }

}

