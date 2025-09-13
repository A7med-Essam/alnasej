using AlnaseejErp.Domain.DTOs.ProductionManagement;
using AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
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
        public void TransOutHdrProfile()
        {
            CreateMap<TblTransOutHdr, TransOutHdrDto>()
                .ForMember(dest => dest.TransOutDtlDtos, option => option.MapFrom(source => source.TblTransOutDtls));

            CreateMap<TblTransOutHdr, TransOutHdrDTlDto>()
              .ForMember(dest => dest.fTotal, option => option.MapFrom(source => (decimal)source.TblTransOutDtls.Sum(x => x.FPrice * x.FQuantity)));

            CreateMap<TblTransOutDtl, TransOutDtlDto>();

            CreateMap<TblTransOutMan, TransOutManDto>();

            CreateMap<TblTransOutHdr, SalesOrderDto>()
                .ForMember(dest => dest.salesOrderDtls, option => option.MapFrom(source => source.TblTransOutDtls));

            CreateMap<TblTransOutDtl, SalesOrderDetailDto>()
                .ForMember(dest => dest.salesOrderDetailModelTypeDtls, option => option.MapFrom(source => source.TblTransOutDtlmodelTypeDtls))
                .ForMember(dest => dest.salesOrderMeasurements, option => option.MapFrom(source => source.TblTransOutMen));

            CreateMap<TblTransOutMan, SalesOrderMeasurementDto>();

            CreateMap<TblTransOutDtlmodelTypeDtl, SalesOrderDetailModelTypeDtlDto>();

            CreateMap<TblTransOutDtl, TblTransOutBom>()
                .ForMember(dest => dest.BomSerial, opt => opt.MapFrom(src => src.BomSerial))
                .ForMember(dest => dest.ItemId, opt => opt.MapFrom(src => src.FItemId))
                .ForMember(dest => dest.FeatureId, opt => opt.MapFrom(src => src.FeatureId))
                .ForMember(dest => dest.UnitId, opt => opt.MapFrom(src => src.FUnitId))
                .ForMember(dest => dest.FQuantity, opt => opt.MapFrom(src => src.FQuantity));

            CreateMap<ProductionOrderDto, TblTransOutHdr>()
                .ForMember(dest => dest.TblTransOutDtls, opt => opt.MapFrom(src => src.ProductionOrderDtls));

            CreateMap<ProductionOrderDtlDto, TblTransOutDtl>()
                .ForMember(dest => dest.FTrans, opt => opt.Ignore());
            CreateMap< TblTransOutDtl, ReturnDtlDto>()
                .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.FItem.FName));



        }
    } 
}
