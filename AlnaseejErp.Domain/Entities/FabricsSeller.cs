using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class FabricsSeller
    {
        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public string Description { get; set; }
        public int FabricBranchId { get; set; }
        public string MobileNo { get; set; }
        public int CommissionValue { get; set; }
        public int BankId { get; set; }
        public string PersonalAccountNo { get; set; }
        public long AccountNo { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
