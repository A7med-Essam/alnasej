using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class CshrMonitor
    {
        public int FUserId { get; set; }
        public DateTime FDate { get; set; }
        public int FInvId { get; set; }
        public decimal FInvValue { get; set; }
        public int PettyCash { get; set; }
        public decimal PettyCashValue { get; set; }
        public int Type { get; set; }
    }
}
