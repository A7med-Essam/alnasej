using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void SalesManagmentProfile()
        {
            
            CreateMap<ManOrderType, SalesOrderTypesDto>().ReverseMap();
            CreateMap<ThobeSize, ThobeSizeDto>().ReverseMap();
            CreateMap<TblTransOutHdr, SizeManSearchDto>().ReverseMap();
            CreateMap<SizeManSearchDto, CustomerDto>()
                .ForMember(dest => dest.FId, opt => opt.MapFrom(src => src.FCustId))
                 .ForMember(dest => dest.FName, opt => opt.MapFrom(src => src.FName))
                 .ForMember(dest => dest.FNameA, opt => opt.MapFrom(src => src.FNameA));
            CreateMap<TblTransOutDtl, SizeManSearchDtlDto>().ReverseMap();


            CreateMap<ManItemProperty, SedaryMeasurementsDto>().ReverseMap();
            CreateMap<SedaryMeasurementsForUpdateDto, ManItemProperty>().ReverseMap();
            CreateMap<ManItemProperty, SerwalMeasurementsDto>();
            CreateMap<SerwalMeasurementsForUpdateDto,ManItemProperty>().ReverseMap();
            CreateMap<ManItemProperty, ThobeMeasurementsDto>();
            CreateMap<ThobeMeasurementsForUpdateDto,ManItemProperty >().ReverseMap();
            CreateMap<ThobeSize, CommonSimpleDTO>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.ArabicName));
            CreateMap<TblItem, SearchItemDto>().ReverseMap();
            CreateMap<TblTatreezOption, SearchTatreezeDto>().ReverseMap();
            CreateMap<ThobeModelOption, SearchThobeModelDto>().ReverseMap();
            CreateMap<TblItem, SearchItembyAccessorynoDto>().ReverseMap();
            CreateMap<Tbluser, CommonSimpleDTO>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Username))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Userid));








        }
    }
}
