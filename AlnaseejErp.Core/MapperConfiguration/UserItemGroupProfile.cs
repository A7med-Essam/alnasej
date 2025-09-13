using AlnaseejErp.Domain.DTOs.Administration;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void UserItemGroupProfile()
        {
            CreateMap<Useritemgroup, UserItemGroupDto>().ReverseMap();
            CreateMap<Useritemgroup, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.UigId))
                .ForMember(des => des.Name, ops => ops.MapFrom(src => src.UigName));
        }
    }
}
