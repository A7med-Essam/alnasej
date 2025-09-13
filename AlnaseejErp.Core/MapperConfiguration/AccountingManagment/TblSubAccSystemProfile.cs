using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.MapperConfiguration
{
 public partial   class MapperConfig
    {

        public void TblSubAccSystemProfile()
        {
            CreateMap<TblSubAccSystem, TblSubAccSystemDto>()
                .ForMember(des => des.Id, ops => ops.MapFrom(src => src.FId))
                .ForMember(des => des.ArabicName, ops => ops.MapFrom(src => src.FSubNameA))
                .ForMember(des => des.EnglishName, ops => ops.MapFrom(src => src.FSubName))
                .ForMember(des => des.SubId, ops => ops.MapFrom(src => src.FSubId))
                .ForMember(des => des.AccountNo, ops => ops.MapFrom(src => src.FAccountNo))
               
                .ReverseMap();

        }
    }
}
