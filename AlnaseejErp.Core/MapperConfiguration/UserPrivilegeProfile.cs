using AlnaseejErp.Domain.DTOs.Administration.UserPrivileges;
using AlnaseejErp.Domain.DTOs.Administration.Users;
using AlnaseejErp.Domain.Entities;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void UserPrivilegeProfile()
        {
            CreateMap<UserPrivilege, UserPrivilegeDto>().ReverseMap();
            CreateMap<UserPrivilege, UserPrivilegePageDto>().ReverseMap();
        }
    }
}
