using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder
{
    public class OrderItemDto
    {
        public OrderItemDto()
        {
            FabricName = "";
            FabricNameA = "";
            FabricQty = 0;
        }

        public long FTransId { get; set; }
        public long ItemId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string Image { get; set; }
        public int ModelId { get; set; }
        public float Quantity { get; set; }
        public int UnitId { get; set; }
        public float? PriceYard { get; set; }
        public float? FabricWidth { get; set; }
        public int Seq { get; set; }
        public string ThobeDescription { get; set; }
        public int? WebSize { get; set; }
        public long FabricId { get; set; }
        public string FabricName { get; set; }
        public string FabricNameA { get; set; }
        public double FabricQty { get; set; }

        public List<ItemModelTypeDetail> ItemModelTypeDetails { get; set; }
    }

    public class ItemModelTypeDetail
    {
        public long ModelTypeId { get; set; }
        public int ModelTypeDtlId { get; set; }
        public string ModelTypeDtlName { get; set; }
        public string ModelTypeDtlNameA { get; set; }
        public string ModelTypeDtlImage { get; set; }
    }
}
