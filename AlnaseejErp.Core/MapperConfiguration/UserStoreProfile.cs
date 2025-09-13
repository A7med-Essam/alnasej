using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.Administration.UserGroups;
using AlnaseejErp.Domain.Entities;

namespace AlnaseejErp.Core.MapperConfiguration
{

    public partial class MapperConfig
    {
        public void UserStoreProfile()
        {
            CreateMap<UserStore, UserStoreDto>().ReverseMap();

        }
    }
}
