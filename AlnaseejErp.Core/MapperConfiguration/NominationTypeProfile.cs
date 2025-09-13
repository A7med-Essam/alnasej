using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void NominationTypeProfile()
        {
            CreateMap<NominationType, NominationTypeDto>().ReverseMap();
            CreateMap<NominationType, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.Id))
                .ForMember(des => des.Name, ops => ops.MapFrom(src => src.ArabicName));

        }
    }
}
