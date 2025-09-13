using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement
{
    public class TransOutDtlSUMDto
    {
        public double Quantity { get; set; }
        public double ItemID { get; set; }
        public int UnitID { get; set; }
        public int ModelID { get; set; }
        public double Rate { get; set; }
        public long BomSerial { get; set; }
        public double Price { get; set; }
    }
}
