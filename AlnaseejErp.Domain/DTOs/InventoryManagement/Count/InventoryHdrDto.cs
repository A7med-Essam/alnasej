using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.Count
{

    public class InventoryHdrDto
    {
        public int InvId { get; set; }
        public int BranchId { get; set; }
        public string Branchname { get; set; }
        public int StoreId { get; set; }
        public string Storename { get; set; }
        public int SubStoreId { get; set; }
        public string SubStoreName { get; set; }
        public string Description { get; set; }
        public float StoreValue { get; set; }
        public float ActualValue { get; set; }
        public float VarianceValue { get; set; }
        public int JournalId { get; set; }
        public int UserId { get; set; }
        public DateTime TransDate { get; set; } = DateTime.Now;
        public bool Posted { get; set; }
        public int PostedBy { get; set; }
        public DateTime PostedDate { get; set; } = DateTime.Now;

        public ICollection<InventoryDtlDto> InventoryDtlDtos { get; set; }
    }


}
