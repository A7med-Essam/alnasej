
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
    public class TblUnitsConversionDto
    {
        public int Id { get; set; }
        public int MeasurementUnitFromId { get; set; }
        public string MeasurementUnitFromName { get; set; }
        public string MeasurementUnitFromNameA { get; set; }
        public int MeasurementUnitToId { get; set; }
        public string MeasurementUnitToName{ get; set; }
        public string MeasurementUnitToNameA{ get; set; }
        public decimal ConversionRate { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
