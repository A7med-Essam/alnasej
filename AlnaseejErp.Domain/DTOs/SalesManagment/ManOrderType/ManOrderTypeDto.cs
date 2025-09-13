using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.ManOrderType
{
    public class ManOrderTypeDto
    {
        public int TypeId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string FDesc { get; set; }
        public float FValue { get; set; }
        public int DaysNumber { get; set; }
    }
}
