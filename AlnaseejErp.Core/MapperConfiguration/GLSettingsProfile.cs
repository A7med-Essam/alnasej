using AlnaseejErp.Domain.DTOs;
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
        public void GLSettingsProfile()
        {
            CreateMap<Glsetting, GLSettingsDto>().ReverseMap();
           
        }
    }
}
