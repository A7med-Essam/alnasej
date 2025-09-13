using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void AccountingSettingProfile()
        {
            CreateMap<Glsetting, AccountingSettingDto>().ReverseMap();
          
        }
    }
}
