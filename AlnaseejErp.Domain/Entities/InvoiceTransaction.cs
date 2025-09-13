using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class InvoiceTransaction
    {
        public int InvoiceCode { get; set; }
        public int FCustomerId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal InvoiceValue { get; set; }
        public float Discount { get; set; }
        public decimal Remain { get; set; }
        public decimal? Rest { get; set; }
        public decimal? TotalCash { get; set; }
        public decimal? TotalCredit { get; set; }
        public decimal? TotalDownPayement { get; set; }
        public string CustomerName { get; set; }
        public string CustomerArabicName { get; set; }
        public string Currency { get; set; }
        public string CurrencyArabicName { get; set; }
        public string Description { get; set; }
    }
}
