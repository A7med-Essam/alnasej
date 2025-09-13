using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class UserCash
    {
        public int FId { get; set; }
        public int UserId { get; set; }
        public int CashId { get; set; }
        public bool Bind { get; set; }
    }
}
