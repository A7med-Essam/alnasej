using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.Cost
{
    public class CostDto
    {
        public int Id { get; set; }
        public int FBranchId { get; set; }
        public int StoreId { get; set; }
        public int TypeId { get; set; }
        public long FItemId { get; set; }
        public float FQuantity { get; set; }
        public float FCostRate { get; set; }
        public DateTime FDate { get; set; }
        public int FUserId { get; set; }
        public bool FActive { get; set; }
        public DateTime FRepDate { get; set; }
        public bool FReplicated { get; set; }
    }
}
