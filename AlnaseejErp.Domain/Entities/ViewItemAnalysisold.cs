using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewItemAnalysisold
    {
        public long FId { get; set; }
        public double Qpurchase { get; set; }
        public int NoOfPurchase { get; set; }
        public double ValuePurchase { get; set; }
        public double Qsales { get; set; }
        public int NoOfSales { get; set; }
        public double ValueSales { get; set; }
        public double Qreturn { get; set; }
        public int NoOfReturn { get; set; }
        public double ValueReturn { get; set; }
        public double CostSales { get; set; }
    }
}
