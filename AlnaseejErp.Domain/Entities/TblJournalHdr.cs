using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblJournalHdr
    {
        public TblJournalHdr()
        {
            TblJournalDtls = new HashSet<TblJournalDtl>();
        }

        public int FId { get; set; }
        public bool Manual { get; set; }
        public int ManualId { get; set; }
        public string UserManualId { get; set; }
        public int TransactionTypeId { get; set; }
        public long Serial { get; set; }
        public string FEntryId { get; set; }
        public DateTime FEntryDate { get; set; }
        public int FJournalType { get; set; }
        public int FCompId { get; set; }
        public int FBranchId { get; set; }
        public string FNotes { get; set; }
        public DateTime FSaveDate { get; set; }
        public int FSaverMan { get; set; }
        public DateTime FEditDate { get; set; }
        public int FEditorMan { get; set; }
        public DateTime FOkDate { get; set; }
        public int FOkMan { get; set; }
        public bool FOk { get; set; }
        public decimal? FTotalD { get; set; }
        public decimal? FTotalC { get; set; }
        public bool FDeleted { get; set; }
        public int FAccSystem { get; set; }
        public bool LomarRp { get; set; }

        public virtual TblJournalType FJournalTypeNavigation { get; set; }
        public virtual ICollection<TblJournalDtl> TblJournalDtls { get; set; }
    }
}
