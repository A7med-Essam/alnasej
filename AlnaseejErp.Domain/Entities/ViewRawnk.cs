using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewRawnk
    {
        public DateTime? FDate { get; set; }
        public double? TransactionValue { get; set; }
        public int FType { get; set; }
        public string TypeNameA { get; set; }
    }
}
