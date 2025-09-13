using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblInventoryHdr
    {
        public TblInventoryHdr()
        {
            TblInventoryDtls = new HashSet<TblInventoryDtl>();
        }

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

        public virtual ICollection<TblInventoryDtl> TblInventoryDtls { get; set; }
    }
}
