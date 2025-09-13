using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder
{
    public class ProductionItemSimpleDTO
    {
        public long ModelId { get; set; }
        public long Id { get; set; }
        public string Name { get; set; }
        public int FType { get; set; }
        public float FPrice { get; set; }
    }
}
