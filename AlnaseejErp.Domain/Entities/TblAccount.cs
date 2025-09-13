using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblAccount
    {
        public TblAccount()
        {
            ManCosts = new HashSet<ManCost>();
            TblJournalDtls = new HashSet<TblJournalDtl>();
        }

        public long Id { get; set; }
        public long? ParentId { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public string Description { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool? HaveSub { get; set; }
        public int? AccountLevel { get; set; }
        public int? AccountTypeId { get; set; }
        public int? AccountCloseTypeId { get; set; }
        public int AccountGroupId { get; set; }
        public decimal DebitOpenBalance { get; set; }
        public decimal CreditOpenBalance { get; set; }
        public bool HaveCostCenter { get; set; }
        public long CostCenterId { get; set; }
        public bool HaveAccountAnalysis { get; set; }
        public int AccountAnalysisTypeId { get; set; }
        public bool HaveAccountActivity { get; set; }
        public long AccountActivityId { get; set; }
        public bool IsDeleted { get; set; }
        public bool Active { get; set; }

        public virtual ICollection<ManCost> ManCosts { get; set; }
        public virtual ICollection<TblJournalDtl> TblJournalDtls { get; set; }
    }
}
