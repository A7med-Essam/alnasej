using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblExtraPrice
    {
        public int FId { get; set; }
        public long FItemId { get; set; }
        public decimal? FPrice1 { get; set; }
        public decimal? FPrice2 { get; set; }
        public decimal? FPrice3 { get; set; }
        public decimal? FPrice4 { get; set; }
        public bool? FActive { get; set; }
        public DateTime? FDate { get; set; }
        public decimal FPprice1 { get; set; }
        public decimal FPprice2 { get; set; }
        public decimal FPprice3 { get; set; }
        public decimal FPprice4 { get; set; }

        public virtual TblItem FItem { get; set; }
    }
}
