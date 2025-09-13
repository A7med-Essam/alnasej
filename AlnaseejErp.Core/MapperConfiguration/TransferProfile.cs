using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Domain.DTOs.InventoryManagement;
using System.Collections.Generic;
using AlnaseejErp.Domain.DTOs.InventoryManagement.GoodReceived;
using AlnaseejErp.Domain.DTOs.InventoryManagement.Transfer;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.InventoryManagement.GoodTransfer;
using AlnaseejErp.Domain.DTOs.InventoryManagement.WithdrawRawMaterial;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void TransferProfile()
        {
            CreateMap<TblTransferDtl, GoodRecieveDtlDto>()
                 .ForMember(dest => dest.ItemId, opt => opt.MapFrom(src => src.FItemId))
                 .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.FItem.FName))
                  .ForMember(dest => dest.InvoiceOreder, opt => opt.MapFrom(src => src.InvoiceOrder));




            CreateMap<TblTransferHdr, GoodRecieveHdrDto>()
               .ForMember(dest => dest.FId, opt => opt.MapFrom(src => src.FId));

            CreateMap<SP_TransferHdrDto, GoodRecieveHdrDto>()
              .ForMember(dest => dest.FId, opt => opt.MapFrom(src => src.FId))
                    .ForMember(dest => dest.Posted, opt => opt.MapFrom(src => src.FPosted));

            // good transfer
            CreateMap<TblTransferDtl, TransferDtlDto>()
                .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.FItem.FName))
                .ForMember(dest => dest.ItemNameA, opt => opt.MapFrom(src => src.FItem.FNameA));

            CreateMap<TblTransferHdr, TransferHdrDto>()
                .ForMember(dest => dest.TransferDtlDtos, opt => opt.MapFrom(src => src.TblTransferDtls));

            CreateMap<TblTransferHdr, PrintGoodTransferDto>()
                .ForMember(dest => dest.TransferDtlDtos, opt => opt.MapFrom(src => src.TblTransferDtls));

            CreateMap<GoodTransferDto, TblTransferHdr>()
                .ForMember(dest => dest.TblTransferDtls, opt => opt.MapFrom(src => src.TransferDtls));

            CreateMap<GoodTransferDtlDto, TblTransferDtl>()
                 .ForMember(dest => dest.FItem, opt => opt.Ignore())
                 .ForMember(dest => dest.FTrans, opt => opt.Ignore())
                 .ForMember(dest => dest.FUnit, opt => opt.Ignore())
                 .ForMember(dest => dest.Feature, opt => opt.Ignore());

            // withdraw raw material.
            CreateMap<WithdrawRawMaterialDto, TblTransferHdr>()
                .ForMember(dest => dest.TblTransferDtls, opt => opt.MapFrom(src => src.TransferDtls));

            CreateMap<WithdrawRawMaterialDto, TblTransferDtl>()
                 .ForMember(dest => dest.FItem, opt => opt.Ignore())
                 .ForMember(dest => dest.FTrans, opt => opt.Ignore())
                 .ForMember(dest => dest.FUnit, opt => opt.Ignore())
                 .ForMember(dest => dest.Feature, opt => opt.Ignore());

            CreateMap<TblTransferHdr, SearchTransferOrderDto>();

            CreateMap<TblTransferHdr, PrintWithdrawRawMaterialDto>()
                .ForMember(dest => dest.TransferDtlDtos, opt => opt.MapFrom(src => src.TblTransferDtls));
        }
    }
}
