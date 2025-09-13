using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders
{
    public class PostProductionOrderDto
    {
        public int TransOutID { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public List<ItemDto> Items { get; set; }
    }

    public class ItemDto
    {
        public int ModelID { get; set; }
        public float FQuantity { get; set; }
    }
}
