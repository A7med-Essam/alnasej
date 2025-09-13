using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem.Cities;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.MapperConfiguration
{

    public partial class MapperConfig
    {
        public void CtiyProfile()
        {
            CreateMap<City, CityDto>().ReverseMap();
            CreateMap<City, CityModelDto>().ForMember(dest => dest.StateDto, act => act.MapFrom(src => src.State))
                .PreserveReferences()
                .ReverseMap();
            CreateMap<City, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.Id))
                .ForMember(des => des.Name, ops => ops.MapFrom(src => src.ArabicName));

        }
    }
}
