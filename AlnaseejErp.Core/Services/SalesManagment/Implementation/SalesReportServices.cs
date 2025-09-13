using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Linq;

namespace AlnaseejErp.Core.Services.SalesManagment.Implementation
{
    public class SalesReportServices : ISalesReportServices
    {
        private ISalesOrdersHdrRepository _salesOrdersHdrRepository;
        private ISalesOrdersReadyDtlRepository _SalesOrdersReadyDtlRepository;


        public SalesReportServices(ISalesOrdersHdrRepository salesOrdersHdrRepository, ISalesOrdersReadyDtlRepository salesOrdersReadyDtlRepository)
        {
            _salesOrdersHdrRepository = salesOrdersHdrRepository;
            _SalesOrdersReadyDtlRepository = salesOrdersReadyDtlRepository;


        }
        public PaginationObject<CashInvoiceReportDto> GetCashInvoiceReport(FilterCashInvoiceReportDto filter, int pageNum, int pageSize)
        {
            try
            {
                var salesOrders = _salesOrdersHdrRepository.GetListIncluding2(a =>
                   (string.IsNullOrEmpty(filter.InvoiceNo.ToString()) || a.FInvId == filter.InvoiceNo) &&
                   (string.IsNullOrEmpty(filter.CustomerNo.ToString()) || a.FCustomerId == filter.CustomerNo) &&
                   (filter.From == null || filter.From <= a.FDate.Date) &&
                   (filter.To == null || filter.To >= a.FDate.Date) &&
                   (string.IsNullOrEmpty(filter.UserId) || a.FPlayer.ToString() == filter.UserId), a => a.FCustomer).OrderByDescending(a=>a.FInvId);
                var data = salesOrders.Select(r => new CashInvoiceReportDto()
                {

                    InvoiceNo = r.FInvId,
                    InvoiceDate = r.FDate,
                    CustomerNo = r.FCustomerId,
                    fMobile = r.FCustomer.FMobile,
                    CustomerName = r.FCustomer.FName,
                    TotalValue = r.FTotal,
                    DiscountValue = r.FDiscVal,
                    NetValue = r.FInvValue,
                    TaxValue = r.FTaxVal,
                });
                return Shared.Helpers.PaginationHelper.Create(data, pageNum, pageSize);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }

        public PaginationObject<CashInvoiceItemsReportDto> GetCashInvoiceItemsReport(FilterCashInvoiceReportDto filter, int pageNum, int pageSize)
        {
            try
            {
                var salesOrders = _SalesOrdersReadyDtlRepository.GetListIncluding2(a =>
                    (string.IsNullOrEmpty(filter.InvoiceNo.ToString()) || a.FInvId == filter.InvoiceNo) &&
                    (string.IsNullOrEmpty(filter.BranchId.ToString()) || a.FInv.FBranchId.ToString() == filter.BranchId) &&
                    (filter.From == null || filter.From <= a.FInv.FDate.Date) &&
                    (filter.To == null || filter.To >= a.FInv.FDate.Date) && a.FInv.FType == 27 && a.FInv.FTransed
                    , a => a.FInv, a => a.FItemCodeNavigation).OrderByDescending(a => a.FInvId).GroupBy(a => new { a.FItemCode, a.FItemCodeNavigation.FName, a.FItemCodeNavigation.FNameA, a.FPrice });
                var data = salesOrders.Select(r => new CashInvoiceItemsReportDto()
                {

                    ItemNo = r.Key.FItemCode,
                    ItemEnglishName = r.Key.FName,
                    ItemArabicName = r.Key.FNameA,
                    ItemPrice = r.Key.FPrice,
                    Quantity = r.Sum(x => x.FQuantity),
                    TotalValue = Convert.ToDouble(r.Sum(x => x.FQuantity)) * Convert.ToDouble(r.Key.FPrice),
                });
                return Shared.Helpers.PaginationHelper.Create(data, pageNum, pageSize);

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }
    }
}
