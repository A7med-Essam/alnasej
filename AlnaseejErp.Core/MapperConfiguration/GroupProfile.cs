using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Domain.DTOs.ProductManagement.Group;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void GroupProfile()
        {
            CreateMap<TblGroup, TblGroupDto>().ReverseMap();
            CreateMap<TblGroup, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.FId))
                .ForMember(des => des.Name, ops => ops.MapFrom(src => src.FNameA));
        }
    }
}
