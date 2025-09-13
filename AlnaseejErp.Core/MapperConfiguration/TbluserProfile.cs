
using AlnaseejErp.Domain.DTOs.Administration.UserGroups;
using AlnaseejErp.Domain.DTOs.Administration.Users;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void TblUserProfile()
        {    
            CreateMap<Tbluser, TblUserDto>().ReverseMap();
            CreateMap<Tbluser, LoggedUserInfoDTO>()
                .ForMember(des => des.Lang, ops => ops.MapFrom(src =>(Shared.Enum.Language)src.Lang));
            
            CreateMap<Tbluser, UserInfoDTO>().ReverseMap();
            CreateMap<Tbluser, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.Userid))
                .ForMember(des => des.Name, ops => ops.MapFrom(src => src.Username));
        }
    }
}
