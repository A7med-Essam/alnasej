using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void BranchProfile()
        {
            CreateMap<UserBranch, UserBrancheDto>().ReverseMap();
            CreateMap<TblBranch, BranchesDto>().ReverseMap();
            CreateMap<TblBranch, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.FId))
                .ForMember(des => des.Name, ops => ops.MapFrom(src => src.FNameA));
        }
    }
}
