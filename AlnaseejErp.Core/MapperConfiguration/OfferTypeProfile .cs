
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.OfferManagment;
using AlnaseejErp.Domain.DTOs.OfferMangment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void OfferTypeProfile()
        {
            CreateMap<OfferType, OfferTypeDto>().ReverseMap();

            CreateMap<OfferReason, OfferReasonDto>().ReverseMap();


            CreateMap<OfferReason, CommonSimpleDTO>()
                 .ForMember(d => d.Id, options => options.MapFrom(s => s.Id))
                 .ForMember(d => d.Name, options => options.MapFrom(s =>GlobalParam.IsArabic ? s.ArabicName : s.EnglishName ));

            CreateMap<OfferType, CommonSimpleDTO>()
                 .ForMember(d => d.Id, options => options.MapFrom(s => s.Id))
                 .ForMember(d => d.Name, options => options.MapFrom(s => s.EnglishName));


        }
    }
}
