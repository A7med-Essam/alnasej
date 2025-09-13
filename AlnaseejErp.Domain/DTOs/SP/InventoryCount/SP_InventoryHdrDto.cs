using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.InventoryCount
{
  public  class SP_InventoryHdrDto
    {
        [Key]
        public int InvId { get; set; }
        public int BranchId { get; set; }
        public int StoreId { get; set; }
        public int SubStoreId { get; set; }
        public string Description { get; set; }
        public float StoreValue { get; set; }
        public float ActualValue { get; set; }
        public float VarianceValue { get; set; }
        public int JournalId { get; set; }
        public int UserId { get; set; }
        public DateTime TransDate { get; set; } 
        public bool Posted { get; set; }
        public int PostedBy { get; set; }
        public DateTime PostedDate { get; set; } 

    }
}
