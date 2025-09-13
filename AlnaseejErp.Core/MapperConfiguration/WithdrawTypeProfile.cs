using AlnaseejErp.Domain.DTOs.InventoryManagement.WithdrawTypes;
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
        public void WithdrawTypeProfile()
        {
            CreateMap<WithdrawType, WithdrawTypeDto>().ReverseMap();
            CreateMap<WithdrawType, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.Id))
                .ForMember(des => des.Name, ops => ops.MapFrom(src => src.ArabicName));
        }
    }
}
