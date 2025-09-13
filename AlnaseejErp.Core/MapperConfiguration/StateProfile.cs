using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Domain.DTOs.MainSystem.States;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void StateProfile()
        {
            CreateMap<State, StateDto>().ReverseMap();
            CreateMap<State, StateModelDto>().ForMember(dest => dest.Country, act => act.MapFrom(src => src.Country))
                .PreserveReferences()
                .ReverseMap();
            CreateMap<State, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.Id))
                .ForMember(des => des.Name, ops => ops.MapFrom(src => src.ArabicName));
        }
    }
}
