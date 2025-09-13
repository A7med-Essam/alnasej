using AlnaseejErp.Domain.Abstraction.OfferManagment;
using AlnaseejErp.Domain.Abstraction.OfferMangment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.OfferManagement
{
    public class ItemsOfferRepository : Repository<ItemsOffer>, IItemsOfferRepository
    {
        public ItemsOfferRepository(DbContext context) : base(context)
        {

        }
    }
}
