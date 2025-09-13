using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class BldEmptyRented
    {
        public int FId { get; set; }
        public int FOwnerId { get; set; }
        public int? Empty { get; set; }
        public int? Rented { get; set; }
        public int? Bought { get; set; }
        public int? Total { get; set; }
    }
}
