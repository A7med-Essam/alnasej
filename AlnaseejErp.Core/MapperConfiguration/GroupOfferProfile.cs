
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.OfferManagment;
using AlnaseejErp.Domain.DTOs.OfferMangment;
using AlnaseejErp.Domain.Entities;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void GroupOfferProfile()
        {
           CreateMap<Offer, GroupOfferDto>().ReverseMap();
           CreateMap<Offer, GroupOfferForCreatUpdateDto>().ReverseMap();
           CreateMap<ItemsOffer, ItemsOfferDto>().ReverseMap();
           CreateMap<ItemsOffer, ItemsOfferCreatUpdateDto >().ReverseMap();





        }
    }
}
