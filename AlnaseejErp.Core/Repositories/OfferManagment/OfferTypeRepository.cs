using AlnaseejErp.Domain.Abstraction.OfferManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.OfferManagement
{
    public class OfferTypeRepository : Repository<OfferType>, IOfferTypeRepository
    {
        public OfferTypeRepository(DbContext context):base(context)
        {

        }
    }
}
