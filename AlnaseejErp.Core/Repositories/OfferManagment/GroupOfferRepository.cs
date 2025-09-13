using AlnaseejErp.Domain.Abstraction.OfferManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.OfferManagement
{
    public class GroupOfferRepository : Repository<Offer>, IGroupOfferRepository
    {
        public GroupOfferRepository(DbContext context):base(context)
        {

        }
    }
}
