using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewAllContractInstallment
    {
        public int FBuildingId { get; set; }
        public int FUnitId { get; set; }
        public int FId { get; set; }
        public string FName { get; set; }
        public DateTime FDate { get; set; }
        public decimal FRemain { get; set; }
        public string FType { get; set; }
    }
}
