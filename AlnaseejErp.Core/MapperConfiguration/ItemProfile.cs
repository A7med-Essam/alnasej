
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.InventoryReport;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void ItemProfile()
        {
            CreateMap<TblItem, TblItemDto>().ReverseMap();
            CreateMap<TblItem, CommonSimpleDTO>()
                  .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.FId))
                  .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FName + " - "+src.FId.ToString()));

            CreateMap<TblItemsType, TblItemsTypeDto>().ReverseMap();
            //CreateMap<TblItem, CommonSimpleDTO>()
            //    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.FId))
            //     .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FNameA));

            CreateMap<SP_StoreItemDto, CommonSimpleDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.FId))
                 .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FNameA));

            CreateMap<TblItem, SearchItemsReportDto>()
                .ForMember(dest => dest.ItemID, opt => opt.MapFrom(src => src.FId))
                .ForMember(dest => dest.ArabicName, opt => opt.MapFrom(src => src.FNameA))
                .ForMember(dest => dest.EnglishName, opt => opt.MapFrom(src => src.FName))
                .ForMember(dest => dest.SmallPrice, opt => opt.MapFrom(src => src.FUnitPriceXs));


        }
    }
}
