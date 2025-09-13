using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void SocialStatusProfile()
        {
            CreateMap<SocialStatus, SocialStatusDto>().ReverseMap();
            CreateMap<SocialStatus, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.Id))
                .ForMember(des => des.Name, ops => ops.MapFrom(src => src.ArabicName));
        }
    }
}
