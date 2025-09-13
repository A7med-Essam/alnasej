using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class UserBranch
    {
        public int FId { get; set; }
        public int UserId { get; set; }
        public int BranchId { get; set; }
        public bool Bind { get; set; }
    }
}
