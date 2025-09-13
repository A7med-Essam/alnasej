using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblJournalDtlCostingCenter
    {
        public int Serial { get; set; }
        public int JournalHdrId { get; set; }
        public int JournalDtlId { get; set; }
        public int CostCenterId { get; set; }
        public decimal Value { get; set; }
    }
}
