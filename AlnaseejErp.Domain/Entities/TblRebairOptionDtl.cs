using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblRebairOptionDtl
    {
        public int Id { get; set; }
        public int? FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public decimal? FPrice { get; set; }
    }
}
