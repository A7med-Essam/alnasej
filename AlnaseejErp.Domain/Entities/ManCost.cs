using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ManCost
    {
        public int CostId { get; set; }
        public string FNameA { get; set; }
        public string FName { get; set; }
        public long AccountId { get; set; }
        public string FDesc { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }

        public virtual TblAccount Account { get; set; }
    }
}
