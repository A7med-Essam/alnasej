using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblJournalType
    {
        public TblJournalType()
        {
            TblJournalHdrs = new HashSet<TblJournalHdr>();
        }

        public int FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public int? FParentId { get; set; }
        public byte FSerType { get; set; }
        public int FSerial { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }

        public virtual ICollection<TblJournalHdr> TblJournalHdrs { get; set; }
    }
}
