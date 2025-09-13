using AlnaseejErp.Domain.DTOs.AccountingManagement;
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
        public void TblJournalTypProfile()
        {
            CreateMap<TblJournalType, TblJournalTypeDto>()
                .ForMember(des=>des.Id,ops=>ops.MapFrom(src=>src.FId))
                .ForMember(des => des.ArabicName, ops => ops.MapFrom(src => src.FNameA))
                .ForMember(des => des.EnglishName, ops => ops.MapFrom(src => src.FName))
                .ForMember(des => des.ParentId, ops => ops.MapFrom(src => src.FParentId))
                .ForMember(des => des.SerType, ops => ops.MapFrom(src => src.FSerType))
                .ForMember(des => des.Serial, ops => ops.MapFrom(src => src.FSerial))
                .ReverseMap();

        }
    }
}
