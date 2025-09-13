using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.InventoryCount
{
   public class Sp_ShowInventoryCountDto
    {
        [Key]
        public long ItemID { get; set; }
        public int InvId { get; set; }
        public string  ItemNameEN { get; set; }
        public string  ItemNameAR { get; set; }
        public int  UnitID  { get; set; }
        public int FeatureID { get; set; }
        public double   StoreQuantity { get; set; }
        public int ActualQuantity { get; set; }
        public int DifferenceQuantity { get; set; }
        public System.Single Cost { get; set; }
    }
}
