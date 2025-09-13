using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductionManagement
{
    public class ManOrderDtlBarcodeRepository : Repository<ManOrderDtlBarcode>, IManOrderDtlBarcodeRepository
    {
        public ManOrderDtlBarcodeRepository(DbContext context) : base(context)
        {
        }
    }
}
