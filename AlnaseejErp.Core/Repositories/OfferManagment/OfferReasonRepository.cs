using AlnaseejErp.Domain.Abstraction.OfferManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.OfferManagement
{
    public class OfferReasonRepository : Repository<OfferReason>, IOfferReasonRepository
    {
        public OfferReasonRepository(DbContext context):base(context)
        {

        }
    }
}
