using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblSubAccSystem
    {
        public int FId { get; set; }
        public int FSubId { get; set; }
        public string FSubName { get; set; }
        public string FSubNameA { get; set; }
        public long FAccountNo { get; set; }
    }
}
