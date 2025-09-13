using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.Administration;
using AlnaseejErp.Domain.Entities;

namespace AlnaseejErp.Core.MapperConfiguration
{

    public partial class MapperConfig
    {
        public void ModelPriceSettingProfile()
        {
            CreateMap<ModelPriceSetting, ModelPriceSettingDto>().ReverseMap();

        }
    }
}
