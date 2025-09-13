
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AutoMapper;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void UnitConversionProfile()
        {
            CreateMap<UnitsConversion, TblUnitsConversionDto>()
                 .ForMember(a => a.MeasurementUnitFromId,
                 opt => opt.MapFrom(src => src.MeasurementUnitFrom))
                 .ForMember(a => a.MeasurementUnitToId,
                 opt => opt.MapFrom(src => src.MeasurementUnitTo))
                 .ForMember(a => a.MeasurementUnitFromName, opt => opt.Ignore())
                 .ForMember(a => a.MeasurementUnitFromNameA, opt => opt.Ignore())
                 .ForMember(a => a.MeasurementUnitToName, opt => opt.Ignore())
                 .ForMember(a => a.MeasurementUnitToNameA, opt => opt.Ignore())
                 .ReverseMap();
          
        }
        

    }
}
