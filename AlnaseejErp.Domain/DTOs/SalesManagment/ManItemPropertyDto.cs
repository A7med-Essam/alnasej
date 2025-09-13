using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment
{
    public class ManItemPropertyDto
    {

        public int PropertyId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string FDesc { get; set; }

        //public int SizeTypeId { get; set; }
        //public int SortIndex { get; set; }
        //public bool IsHalf { get; set; }
        //public bool IsXml { get; set; }
        //public string XmlName { get; set; }
        //public string XmlAbbreviation { get; set; }
        public int MinimumValue { get; set; }
        public int MaximumValue { get; set; }
        public int DefaultValue { get; set; }
        public string Link { get; set; }
        //public decimal SmallFit { get; set; }
        //public decimal SlimFit { get; set; }
        //public decimal SuperSlimFit { get; set; }
        //public decimal LooseFit { get; set; }
        //public bool IsSystem { get; set; }
        public bool Active { get; set; }
        //public bool IsDeleted { get; set; }

    }
}
