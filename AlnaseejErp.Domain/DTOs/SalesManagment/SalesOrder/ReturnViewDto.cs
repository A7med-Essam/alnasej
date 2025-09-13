using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder
{
    public class ReturnViewDto
    {
        public DateTime TransDate { get; set; }
        public int ReturnNo { get; set; }
        public long ItemId { get; set; }
        public string ItemName { get; set; }
        public float Quantity { get; set; }
        public float Price { get; set; }
        public float CostRate { get; set; }

    }
}
