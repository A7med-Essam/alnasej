using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewPlayerAccount
    {
        public int DocCode { get; set; }
        public DateTime DocDate { get; set; }
        public int FType { get; set; }
        public string TypeName { get; set; }
        public double? Dept { get; set; }
        public double? Credit { get; set; }
        public int PlayerId { get; set; }
        public string FDescription { get; set; }
        public bool FTransed { get; set; }
        public int OpCode { get; set; }
    }
}
