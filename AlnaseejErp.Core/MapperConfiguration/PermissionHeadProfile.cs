using AlnaseejErp.Domain.DTOs.Administration;
using AlnaseejErp.Domain.Entities;

namespace AlnaseejErp.Core.MapperConfiguration
{

     public partial class  MapperConfig
    {
         public void PermissionHeadProfile()
         {
             CreateMap<Tblpermissionhead, PermissionHeadDto>().ReverseMap();

         }
     }
}
