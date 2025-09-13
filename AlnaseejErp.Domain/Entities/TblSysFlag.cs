using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblSysFlag
    {
        public int FId { get; set; }
        public bool? FTransflag { get; set; }
        public byte AlertItems { get; set; }
        public byte AlertCustomer { get; set; }
    }
}
