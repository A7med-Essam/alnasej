using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SealseOrederRady
{
    public class InvoiceSummaryDto
    {
        public float TotalPrice { get; set; }
        public float DiscVal { get; set; }
        public float DiscountPercent { get; set; }
        public double NetValueWithoutVAT { get; set; }
        public double Tax { get; set; }
        public double TaxValue { get; set; }
        public double NetPrice { get; set; }
    }
}