using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder
{
    public class SalesOrderDto
    {
        public SalesOrderDto() {}

        public int FID { get; set; }
        public int FCustID { get; set; }
        public int SubType { get; set; } // cash type
        public int AgentID { get; set; } // sales man
        public string FDesc { get; set; }
        public float FInvValue { get; set; }
        public float FValue { get; set; }
        public float UrgentValue { get; set; }
        public DateTime FDate { get; set; }
        public DateTime ValidUntil { get; set; }
        public int ManOrderTypeId { get; set; }
        public float DiscValue { get; set; }
        public float DiscPercentage { get; set; }
        public float TaxPercent { get; set; }
        public float TaxValue { get; set; }
        public bool FPosted { get; set; }

        public IEnumerable<SalesOrderDetailDto> salesOrderDtls { get; set; }
    }
}
