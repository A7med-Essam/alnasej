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
        public void CostingTypeProfile()
        {
            CreateMap<TblCostingType, CostingTypeDto>().ReverseMap();
            CreateMap<TblCostingType, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.CostingTypeId))
                .ForMember(des => des.Name, ops => ops.MapFrom(src => src.FNameA));
        }
    }
}
