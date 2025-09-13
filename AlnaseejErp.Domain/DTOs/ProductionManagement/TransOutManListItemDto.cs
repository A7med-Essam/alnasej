using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement
{
    public class TransOutManDto
    {
        public int FTransId { get; set; }
        public long FItemId { get; set; }
        public int Seq { get; set; }
        public int PropertyId { get; set; }
        public float FValue { get; set; }
        public DateTime FExpDate { get; set; }
        public int FeatureId { get; set; }
        public string FDesc { get; set; }
        public int FValueInvoice { get; set; }
    }
}
