using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.ProductionManagement
{
    [Keyless]
    public class SP_ManOrderRecieveDto
    {
        public int FID { get; set; }
        public long HdrID { get; set; }
        public string FName { get; set; }
        public string FDesc { get; set; }
        public long SalesOrderID { get; set; }
        public int ManualSalesOrderNo { get; set; }
        public DateTime FDate { get; set; }
        public double FQuantity { get; set; }
        public string FNameA { get; set; }
        public DateTime ValidUntil { get; set; }
        public int ManOrderTypeId { get; set; }
        public int FCustID { get; set; }
        public string CustomerName { get; set; }
        public string MobileNo { get; set; }
    }
}
