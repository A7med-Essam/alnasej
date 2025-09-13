using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder
{
    public class SalesOrderMeasurementDto
    {
        public int FId { get; set; }
        public int FTransDtlId { get; set; }
        public long FItemId { get; set; }
        public int PropertyId { get; set; }
        public float FValue { get; set; }
        public int Seq { get; set; }
        public int FeatureId { get; set; }
    }
}
