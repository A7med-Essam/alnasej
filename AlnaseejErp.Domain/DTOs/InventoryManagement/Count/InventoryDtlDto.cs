using AlnaseejErp.Domain.DTOs.ProductManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.Count
{
    public class InventoryDtlDto
    {
        public long ItemID { get; set; }
        public int InvId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameA { get; set; }
        public int UnitId { get; set; }
        public string UnitNameA { get; set; }
        public string UnitName { get; set; }
        public float StoreQuantity { get; set; }
        public float ActualQuantity { get; set; }
        public float DifferenceQuantity { get; set; }
        public float Cost { get; set; }
       
    }


}
