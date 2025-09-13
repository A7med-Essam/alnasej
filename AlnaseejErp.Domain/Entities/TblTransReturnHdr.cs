using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblTransReturnHdr
    {
        public TblTransReturnHdr()
        {
            TblTransReturnDtlCostings = new HashSet<TblTransReturnDtlCosting>();
            TblTransReturnDtls = new HashSet<TblTransReturnDtl>();
        }

        public int FId { get; set; }
        public int Serial { get; set; }
        public int BranchId { get; set; }
        public int StoreIn { get; set; }
        public int SubStoreIn { get; set; }
        public int ReturnTypeId { get; set; }
        public DateTime TransDate { get; set; }
        public int CashId { get; set; }
        public int CustomerId { get; set; }
        public string Description { get; set; }
        public int SalesOrderNo { get; set; }
        public int SalesOrderInvoiceNo { get; set; }
        public int SalesInvoiceNo { get; set; }
        public int UserId { get; set; }
        public int JournalId { get; set; }
        public bool Posted { get; set; }

        public virtual ICollection<TblTransReturnDtlCosting> TblTransReturnDtlCostings { get; set; }
        public virtual ICollection<TblTransReturnDtl> TblTransReturnDtls { get; set; }
    }
}
