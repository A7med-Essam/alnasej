using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment
{
    public class SedaryMeasurementsDto
    {
        public int PropertyId { get; set; }
        public int SortIndex { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string FDesc { get; set; }
        public string Link { get; set; }
        public int MinimumValue { get; set; }
        public int MaximumValue { get; set; }
        public int DefaultValue { get; set; }
        public bool Active { get; set; }
    }
}
