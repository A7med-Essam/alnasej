using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void LocationProfile()
        {
            CreateMap<TblSubStore, TblSubStoreDto>().ReverseMap();
            CreateMap<TblSubStore, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.FSubStoreCode))
                .ForMember(des => des.Name, ops => ops.MapFrom(src => src.FSubStoreNameA));
        }
    }
}
