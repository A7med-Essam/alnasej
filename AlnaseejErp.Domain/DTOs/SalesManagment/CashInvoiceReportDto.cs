using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment
{
    public class CashInvoiceReportDto
    {
        public int InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string fMobile { get; set; }
        public int CustomerNo { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalValue { get; set; }
        public float DiscountValue { get; set; }
        public double NetValue { get; set; }
        public float TaxValue { get; set; }
    }

    public class CashInvoiceItemsReportDto
    {
        public long ItemNo { get; set; }
        public string ItemEnglishName { get; set; }
        public string ItemArabicName { get; set; }
        public double? Quantity { get; set; }
        public decimal ItemPrice { get; set; }
        public double? TotalValue { get; set; }
    }

    public class FilterCashInvoiceReportDto
    {
        public int InvoiceNo { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public int CustomerNo { get; set; }
        public string UserId { get; set; }
        public string BranchId { get; set; }
    }

}
