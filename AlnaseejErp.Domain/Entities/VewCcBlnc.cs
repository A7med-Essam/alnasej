using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewCcBlnc
    {
        public int DocId { get; set; }
        public DateTime Date { get; set; }
        public float? InvValue { get; set; }
        public decimal Depit { get; set; }
        public decimal Credit { get; set; }
        public int FTransed { get; set; }
        public int Type { get; set; }
        public long AccId { get; set; }
        public int Cc1 { get; set; }
        public int Cc2 { get; set; }
        public string Description { get; set; }
    }
}
