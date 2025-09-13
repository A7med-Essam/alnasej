
using AlnaseejErp.Domain.DTOs.Administration.UserGroups;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void TblGrouphdrProfile()
        {
           CreateMap<Tblgrouphdr, TblGrouphdrDto>().ReverseMap();
           CreateMap<Tblgrouphdr, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.Groupid))
               .ForMember(des => des.Name, ops => ops.MapFrom(src => src.Groupnamearabic));

        }
    }
}
