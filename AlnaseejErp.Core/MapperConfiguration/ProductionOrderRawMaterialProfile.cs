using AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders;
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
        public void ProductionOrderRawMaterialProfile()
        {
            CreateMap<ManOrderHdr, ProductionOrderRawMaterialDtlDto>()
                .ForMember(des => des.ProductionOrderID, ops => ops.MapFrom(src => src.HdrId))
               .ForMember(des => des.SalesOrderID, ops => ops.MapFrom(src => src.SalesOrderId))
               .ForMember(des => des.Description, ops => ops.MapFrom(src => src.FDesc))
               .ForMember(des => des.ProductionOperationsTypeID, ops => ops.MapFrom(src => src.SalesOrder.ProductionOperationsTypeId))
               .ForMember(des => des.Date, ops => ops.MapFrom(src => src.FDate))
               .ForMember(des => des.CustomerID, ops => ops.MapFrom(src => src.CustomerId))
               .ForMember(des => des.CustomerName, ops => ops.MapFrom(src => src.Customer.FName))
               ;
        }
    }
}
