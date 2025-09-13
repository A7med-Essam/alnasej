using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder
{
    [Keyless]
    public class SP_GetCustomerSizesBySalesOrderIdDto
    {
        public int PropertyID { get; set; }
        public decimal FValue { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public int SizeTypeID { get; set; }
        public int SortIndex { get; set; }
        public bool IsXml { get; set; }
        public int MinimumValue { get; set; }
        public int MaximumValue { get; set; }
        public int DefaultValue { get; set; }
        public decimal SmallFit { get; set; }
        public decimal SlimFit { get; set; }
        public decimal SuperSlimFit { get; set; }
        public decimal LooseFit { get; set; }
        public bool IsSystem { get; set; }
    }
}
