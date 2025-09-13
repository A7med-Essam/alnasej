using AlnaseejErp.Domain.DTOs.ProductManagement.Model;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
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
        public void ManItemForProductionProfile()
        {
            CreateMap<ManItemForProductionHdr, ProductionItemSimpleDTO>()
                .ForMember(dest => dest.ModelId, opt => opt.MapFrom(src => src.HdrId))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ItemId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FName + " - " + src.FNameA.ToString()))
                .ForMember(dest => dest.FPrice, opt => opt.MapFrom(src => src.FUnitPrice))
                .ForMember(dest => dest.FType, opt => opt.MapFrom(src => src.UnitId));

            CreateMap<ManItemForProductionHdr, ProductionManItemDetailDto>()
                .ForMember(dest => dest.ModelID, opt => opt.MapFrom(src => src.HdrId))
                .ForMember(dest => dest.FabricID, opt => opt.MapFrom(src => src.FkFabricId))
                .ForMember(dest => dest.TatreezeOptionID, opt => opt.MapFrom(src => src.FkTatreezeOprionId))
                .ForMember(dest => dest.ModelTypeDtls, opt => opt.MapFrom(src => src.ManItemForProductionModelTypeDtls));

            CreateMap<TblItem, manItemForProductionDTO>()
                .ForMember(dest => dest.ItemIDDTL, opt => opt.MapFrom(src => src.FId));

            CreateMap<ManItemForProductionDtl, manItemForProductionDTO>()
                .ForMember(dest => dest.HdrID, opt => opt.MapFrom(src => src.Hdr.HdrId))
                .ForMember(dest => dest.ItemID, opt => opt.MapFrom(src => src.Hdr.ItemId))
                .ForMember(dest => dest.ItemIDDTL, opt => opt.MapFrom(src => src.ItemId))
                .ForMember(dest => dest.FeatureID, opt => opt.MapFrom(src => src.FeatureId))
                .ForMember(dest => dest.fquantity, opt => opt.MapFrom(src => src.FQuantity))
                .ForMember(dest => dest.UnitID, opt => opt.MapFrom(src => src.UnitId));

            CreateMap<ManItemForProductionModelTypeDtl, ModelTypeDtlDto>()
                .ForMember(dest => dest.ModelTypeId, opt => opt.MapFrom(src => src.FkModelTypeDtl.ModelTypeId))
                .ForMember(dest => dest.ModelTypeDtlId, opt => opt.MapFrom(src => src.FkModelTypeDtlId));
        }
    }
}
