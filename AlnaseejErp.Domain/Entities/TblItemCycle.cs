using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblItemCycle
    {
        public int FId { get; set; }
        public float BalanceBefore { get; set; }
        public float Recived { get; set; }
        public float Issued { get; set; }
        public long ItemId { get; set; }
        public int StoreId { get; set; }
        public bool LastUnit { get; set; }
        public float BalanceIn { get; set; }
    }
}
