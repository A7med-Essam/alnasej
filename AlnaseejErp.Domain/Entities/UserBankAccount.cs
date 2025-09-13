using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class UserBankAccount
    {
        public int FId { get; set; }
        public int UserId { get; set; }
        public string BanckAccountId { get; set; }
        public bool Bind { get; set; }
    }
}
