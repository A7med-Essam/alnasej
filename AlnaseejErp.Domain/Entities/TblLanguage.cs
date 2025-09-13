using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblLanguage
    {
        public int FId { get; set; }
        public string FNameA { get; set; }
        public string FName { get; set; }
        public bool? FDeleted { get; set; }
        public DateTime? FRepDate { get; set; }
        public int? FBranchId { get; set; }
        public bool? FReplicated { get; set; }
        public string Id2 { get; set; }
        public byte[] Tree { get; set; }
    }
}
