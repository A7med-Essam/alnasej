using AlnaseejErp.Domain.DTOs.SalesManagment.SealseOrederRady;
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

        public void SalesOrderProfile()
        {

            CreateMap<TblSalesOrderDtlgl, SalesOrderDtlDto>()
                .ForMember(dest => dest.InvoiceOrder, opt => opt.MapFrom(src => src.InvoiceOrder))
                .ForMember(dest => dest.FInvId, opt => opt.MapFrom(src => src.FInvId))
                .ForMember(dest => dest.ItemCode, opt => opt.MapFrom(src => src.FItemCode))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.FQuantity))
                .ForMember(dest => dest.TotalItemPrice, opt => opt.MapFrom(src => src.TotalItemPrice))
                .ForMember(dest => dest.FPrice, opt => opt.MapFrom(src => src.FPrice))
                .ForMember(dest => dest.ReturnedQuantity, opt => opt.MapFrom(src => src.ManualQuantity))
                .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.FItemCodeNavigation.FName))
                .ForMember(dest => dest.ItemNameAr, opt => opt.MapFrom(src => src.FItemCodeNavigation.FNameA));

            CreateMap<TblSalesOrderHdr, SalesOrderHdrDto>()
                .ForMember(dest => dest.InvId, opt => opt.MapFrom(src => src.FInvId))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.FDescription))
                .ForMember(dest => dest.CashType, opt => opt.MapFrom(src => src.CashType))
                .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.FCustomerId))
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.FCustomer.FName))
                .ForMember(dest => dest.CustomerMobile, opt => opt.MapFrom(src => src.FCustomer.FMobile))
                .ForMember(dest => dest.Posted, opt => opt.MapFrom(src => src.FTransed))

                //summary
                .ForMember(dest => dest.InvoiceSummaryDto, opt => opt.MapFrom(src => new InvoiceSummaryDto
                {
                    DiscountPercent = src.FDiscount,
                    DiscVal =src.FDiscVal,
                    NetPrice = src.FInvValue,
                    Tax = src.FTax,
                    TaxValue = src.FTaxVal,
                    TotalPrice = src.FValue,
                    NetValueWithoutVAT = (double)src.FTotal - (double)src.FTaxVal
                }))
            .ForMember(dest => dest.SalesOrderDtlDtos, opt => opt.MapFrom(src => src.TblSalesOrderDtlgls));

            //UpdateDto Mapping 
            CreateMap<TblSalesOrderDtlgl, SalesOrderDtlUpdateDto>()
                .ForMember(dest => dest.InvId, opt => opt.MapFrom(src => src.FInvId))
                .ForMember(dest => dest.FItemCode, opt => opt.MapFrom(src => src.FItemCode))
                .ForMember(dest => dest.SoldQuantity, opt => opt.MapFrom(src => src.FQuantity))
                .ForMember(dest => dest.FPrice, opt => opt.MapFrom(src => src.FPrice));

            CreateMap<TblSalesOrderHdr, SalesOrderHdrUpdateDto>()
                .ForMember(dest => dest.InvId, opt => opt.MapFrom(src => src.FInvId))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.FDescription))
                .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.FCustomerId))
               .ForMember(dest => dest.InvoiceSummaryDto, opt => opt.MapFrom(src => new InvoiceSummaryDto
               {
                   DiscountPercent = src.FDiscount,
                   DiscVal = src.FDiscVal,
                   NetPrice = src.FInvValue,
                   Tax = src.FTax,
                   TaxValue = src.FTaxVal,
                   TotalPrice = src.FValue,
                   NetValueWithoutVAT = (double)src.FTotal - (double)src.FTaxVal
               }))
            .ForMember(dest => dest.salesOrderDtlUpdateDtos, opt => opt.MapFrom(src => src.TblSalesOrderDtlgls));

            CreateMap<TblTransReturnDtl, Domain.DTOs.SalesManagment.SalesOrder.ReturnViewDto>()
           .ForMember(dest => dest.ReturnNo, opt => opt.MapFrom(src => src.TransId))
           .ForMember(dest => dest.TransDate, opt => opt.MapFrom(src => src.Trans.TransDate))
           .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.Item.FNameA))
         ;
        }
    }
}