using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void MeasurementUnitProfile()
        {
            CreateMap<TblSlsUnit, TblSlsUnitDto>().ReverseMap();
            CreateMap<TblSlsUnit, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.FId))
               .ForMember(des => des.Name, ops => ops.MapFrom(src => src.FName));
        }
    }
}
