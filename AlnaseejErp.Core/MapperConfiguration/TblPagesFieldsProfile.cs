using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.Administration.TblPagesFields;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void TblPagesFieldsProfile()
        {
            CreateMap<Tblpagesfield, TblPagesFieldsDto>().ForMember(dest => dest.TextNameAr, opt => opt.MapFrom(src => src.Textnamea)).ReverseMap();

            CreateMap<Tblpagesfield, PagesFieldsDto>().ForMember(dest => dest.TextName, opt => opt.MapFrom(src => GlobalParam.IsArabic == false ? src.Textname : src.Textnamea)).ReverseMap();

        }
    }
}
