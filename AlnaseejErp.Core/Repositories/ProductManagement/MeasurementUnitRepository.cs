using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
    public class MeasurementUnitRepository : Repository<TblSlsUnit>, IMeasurementUnitRepository
    {
        public MeasurementUnitRepository(DbContext context) : base(context)
        {
        }
    }
}
