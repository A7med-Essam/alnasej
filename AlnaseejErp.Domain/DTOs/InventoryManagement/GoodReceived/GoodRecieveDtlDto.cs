using AlnaseejErp.Domain.DTOs.ProductManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.GoodReceived
{
   public class GoodRecieveDtlDto
    {
        public int InvoiceOreder { get; set; }
        public int FTransId { get; set; }
        public long ItemId { get; set; }

        public string ItemName { get; set; }

        public float FQuantity { get; set; }
    }
}
