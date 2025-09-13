using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewStoresRoute
    {
        public int FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public int FBranchId { get; set; }
        public bool FDeleted { get; set; }
        public string UserCode { get; set; }
    }
}
