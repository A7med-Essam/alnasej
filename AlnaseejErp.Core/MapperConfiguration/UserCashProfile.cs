using AlnaseejErp.Domain.DTOs.Administration.UserCashes;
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
        public void UserCashProfile()
        {
            CreateMap<UserCash, UserCashDto>().ReverseMap();
            CreateMap<TblCashType, CommonSimpleDTO>()
                .ForMember(dest=>dest.Name,opt=>opt.MapFrom(src=>src.FNameA))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.FId));
        }
    }
}
