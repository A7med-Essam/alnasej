using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class GlAccTran
    {
        public long FId { get; set; }
        public long FParentGroup { get; set; }
        public int FLevel { get; set; }
        public decimal BlncD { get; set; }
        public decimal BlncC { get; set; }
        public decimal TransD { get; set; }
        public decimal TransC { get; set; }
        public int FCurCode { get; set; }
    }
}
