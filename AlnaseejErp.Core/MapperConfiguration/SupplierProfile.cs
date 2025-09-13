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
        public void SupplierProfile()
        {
            CreateMap<TblSupplier, SupplierDto>().ReverseMap();
            CreateMap<TblSupplier, CommonSimpleDTO>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.FId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FNameA));
        }
    }
}
