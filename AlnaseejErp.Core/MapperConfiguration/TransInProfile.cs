using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Domain.DTOs.InventoryManagement;
using System.Collections.Generic;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.InventoryManagement.TransIN;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void TransInProfile()
        {
            CreateMap<TblTransInDtl, TransInDtlDto>();

            CreateMap<TblTransInHdr, TransINHdrDto>()
               .ForMember(dest => dest.TblTransInDtlDtos, opt => opt.MapFrom(src => src.TblTransInDtls))
               .ForMember(dest => dest.chkWithoutVat, opt => opt.MapFrom(src => src.StatusId==1))
               .ForMember(dest => dest.chkPriceWithVat, opt => opt.MapFrom(src => src.StatusId == 2))
               .ForMember(dest => dest.chkPriceWithoutVat, opt => opt.MapFrom(src => src.StatusId == 3));

            CreateMap<TransInDtlUpdateDto, TblTransInDtl>().
               ForMember(dest => dest.Serial, opt => opt.Ignore());

            CreateMap<TransINHdrUpdateDto, TblTransInHdr>()
            //.ForMember(dest => dest.TblTransInDtls, opt => opt.MapFrom(src => src.transInDtlUpdateDtos))
            .ForMember(dest => dest.FId, opt => opt.Ignore());
            //.ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<TblTransInHdr, PrintStockOpeningBalanceDto>()
               .ForMember(dest => dest.TransactionInDtlDtos, opt => opt.MapFrom(src => src.TblTransInDtls));

            CreateMap<TblTransInHdr, PrintInvoiceDto>()
               .ForMember(dest => dest.TransactionInDtlDtos, opt => opt.MapFrom(src => src.TblTransInDtls));

            CreateMap<TblTransInDtl, TransactionINDtlDto>()
                .ForMember(dest => dest.ItemNameA, opt => opt.MapFrom(src => src.FItem.FNameA))
                .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.FItem.FName));
        }
    }
}