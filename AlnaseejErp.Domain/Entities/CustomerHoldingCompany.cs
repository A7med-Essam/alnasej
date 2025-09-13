using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class CustomerHoldingCompany
    {
        public CustomerHoldingCompany()
        {
            TblTransOutHdrs = new HashSet<TblTransOutHdr>();
        }

        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public string Description { get; set; }
        public long AccountNo { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }

        public virtual ICollection<TblTransOutHdr> TblTransOutHdrs { get; set; }
    }
}
