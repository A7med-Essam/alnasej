using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblPayType
    {
        public TblPayType()
        {
            ArApPaymentHdrs = new HashSet<ArApPaymentHdr>();
        }

        public int PayTypeId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }

        public virtual ICollection<ArApPaymentHdr> ArApPaymentHdrs { get; set; }
    }
}
