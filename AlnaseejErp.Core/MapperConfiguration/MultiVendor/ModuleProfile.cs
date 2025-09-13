using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.MultiVendor;
using AlnaseejErp.Domain.MultiVendorEntities;
using AlnaseejErp.Shared;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void ModuleProfile()
        {
            CreateMap<Module, ModuleDto>().ReverseMap();
            CreateMap<Module, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.Id))
                .ForMember(des => des.Name, ops => ops.MapFrom(src => GlobalParam.IsArabic? src.NameEn : src.NameAr));

        }

    }
}
