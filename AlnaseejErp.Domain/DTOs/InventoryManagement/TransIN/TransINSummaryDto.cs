using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.TransIN
{
    public class TransINSummaryDto
    {
        public decimal FInvTotal { get; set; }
        public decimal FDiscVal { get; set; }
        public decimal? NetValue { get; set; }
        public float FTaxPerc { get; set; }
        public decimal FTaxVal { get; set; }
        public decimal FInvValue { get; set; }

    }
}
