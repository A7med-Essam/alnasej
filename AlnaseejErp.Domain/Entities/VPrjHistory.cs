using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VPrjHistory
    {
        public DateTime FDate { get; set; }
        public float DPCust { get; set; }
        public float DPExec { get; set; }
        public float Expences { get; set; }
        public int ContractId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
    }
}
