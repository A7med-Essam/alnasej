using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ArApNotification
    {
        public int Serial { get; set; }
        public int FNoteId { get; set; }
        public DateTime FNoteDate { get; set; }
        public int EntityId { get; set; }
        public short FNoteType { get; set; }
        public decimal FNoteValue { get; set; }
        public string FNoteDesc { get; set; }
        public string FNoteReason { get; set; }
        public int FInvId { get; set; }
        public string FInvDate { get; set; }
        public bool FDeleted { get; set; }
        public DateTime FRepDate { get; set; }
        public int FBranchId { get; set; }
        public bool FReplicated { get; set; }
        public bool FPosted { get; set; }
        public int Currency { get; set; }
        public decimal Rate { get; set; }
        public decimal? LocalValue { get; set; }
        public short SuppCust { get; set; }
        public float FInvPaid { get; set; }
        public float? FInvRemain { get; set; }
        public int DemandId { get; set; }
        public bool LomarRp { get; set; }
        public int JournalId { get; set; }
        public int Salesorderno { get; set; }
        public int Fuid { get; set; }

        public virtual ArApNoteType FNoteTypeNavigation { get; set; }
    }
}
