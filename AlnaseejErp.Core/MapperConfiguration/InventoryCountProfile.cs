using AlnaseejErp.Domain.DTOs.InventoryManagement.Count;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.SP.InventoryCount;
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
        public void InventoryCountProfile()
        {
            // inventory Details 
            CreateMap<InventoryDtlUpdateDto, TblInventoryDtl>()
                .ForMember(dest => dest.DifferenceQuantity, opt => opt.MapFrom(src => src.ActualQuantity - src.StoreQuantity));

            CreateMap<TblInventoryDtl, InventoryDtlDto>()
                .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.Item.FName))
                .ForMember(dest => dest.ItemNameA, opt => opt.MapFrom(src => src.Item.FNameA));

            // inventory Header 
            CreateMap<InventoryHdrUpdatDto, TblInventoryHdr>()
            .ForMember(dest => dest.TblInventoryDtls, opt => opt.MapFrom(src => src.InventoryDtlDtos))
            .ForMember(dest => dest.ActualValue, opt => opt.MapFrom(src => src.InventoryDtlDtos.Sum(dtl => dtl.ActualQuantity)))
            .ForMember(dest => dest.StoreValue, opt => opt.MapFrom(src => src.InventoryDtlDtos.Sum(dtl => dtl.StoreQuantity)));

            CreateMap<TblInventoryHdr, InventoryHdrDto>()
                .ForMember(dest => dest.InventoryDtlDtos, opt => opt.MapFrom(src => src.TblInventoryDtls));

            // SP inventory Header 
            CreateMap<Sp_ShowInventoryCountDto, InventoryDtlDto>()
              .ForMember(dest => dest.ActualQuantity, opt => opt.MapFrom(src => src.ActualQuantity))
              .ForMember(dest => dest.Cost, opt => opt.MapFrom(src => src.Cost))
              .ForMember(dest => dest.DifferenceQuantity, opt => opt.MapFrom(src => src.DifferenceQuantity))
              .ForMember(dest => dest.InvId, opt => opt.MapFrom(src => src.InvId));

            CreateMap<SP_InventoryHdrDto, InventoryHdrDto>().ReverseMap();
        }
    }
}