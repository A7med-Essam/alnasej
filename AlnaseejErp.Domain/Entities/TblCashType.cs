using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblCashType
    {
        public int FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public long BankAccountId { get; set; }
        public long CommissionAccountId { get; set; }
        public decimal CommissionPercent { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
