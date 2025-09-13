using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblLevelFunction
    {
        public int FFunctionId { get; set; }
        public int FLevelId { get; set; }
        public string SqlText { get; set; }
        public string SqlTextA { get; set; }
        public string FDesc { get; set; }
        public string FDescA { get; set; }

        public virtual TblFunction FFunction { get; set; }
        public virtual TblLevel FLevel { get; set; }
    }
}
