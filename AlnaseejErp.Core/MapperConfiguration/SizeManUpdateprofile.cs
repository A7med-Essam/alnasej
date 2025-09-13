using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.ProductionManagement;
using AlnaseejErp.Domain.DTOs.SalesManagment;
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
        public void SizeManUpdateprofile()
        { 
            CreateMap<TblTransOutMan, TransOutManListItemDto>()
                 .ForMember(des => des.FId, ops => ops.MapFrom(src => src.FId))
                 .ForMember(des => des.Name, ops => ops.MapFrom(src => src.Property.FName))
                 .ForMember(des => des.NameA, ops => ops.MapFrom(src => src.Property.FNameA))
                 .ForMember(des => des.FValue, ops => ops.MapFrom(src => src.FValue))
                 .ForMember(des => des.PropertyId, ops => ops.MapFrom(src => src.PropertyId))
                 .ForMember(des => des.FTransDtlId, ops => ops.MapFrom(src => src.FTransDtlId));

            CreateMap<TransOutManListItemDto, TblTransOutMan>()
               
               .ForMember(des => des.FId, ops => ops.MapFrom(src => src.FId))
               .ForMember(des => des.FValue, ops => ops.MapFrom(src => src.FValue))
               .ForMember(des => des.FExpDate, ops => ops.Ignore());
               

            


        }
    }
}
