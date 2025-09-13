using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblGroupSm
    {
        public int FId { get; set; }
        public string FName { get; set; }
        public int? UigId { get; set; }
        public string FFileName { get; set; }
        public string FNumber { get; set; }
        public int? FStatus { get; set; }
    }
}
