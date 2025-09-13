using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.MultiVendor;
using AlnaseejErp.Domain.MultiVendorEntities;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void MultiVendorModuleProfile()
        {
            CreateMap<MultiVendorModule, MultiVendorModuleDto>().ReverseMap();
            CreateMap<Vendor, VendorDto>()
                .ReverseMap();

        }

    }
}
