using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewIncomeStatement
    {
        public long FAccountId { get; set; }
        public decimal? Debt { get; set; }
        public decimal? Credt { get; set; }
        public DateTime FEntryDate { get; set; }
        public int FBranchId { get; set; }
        public bool FPosted { get; set; }
        public bool Documented { get; set; }
    }
}
