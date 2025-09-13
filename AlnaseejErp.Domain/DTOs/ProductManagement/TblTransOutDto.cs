using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
    public class TransOutDto
    {
        public int FTransId { get; set; }
        public long FItemId { get; set; }
        public int Seq { get; set; }
        public int FUnitId { get; set; }
        public int ModelId { get; set; }
        public float FQuantity { get; set; }
        public float FPrice { get; set; }
        public string ModelDesc { get; set; }
        public string ItemDesc { get; set; }
        public float FRest { get; set; }

    }
}
