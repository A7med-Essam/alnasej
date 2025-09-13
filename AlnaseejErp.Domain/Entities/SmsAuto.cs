using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class SmsAuto
    {
        public int SaId { get; set; }
        public string SaMobile { get; set; }
        public int? SaStatus { get; set; }
        public int? SaDisc { get; set; }
        public string SaName { get; set; }
    }
}
