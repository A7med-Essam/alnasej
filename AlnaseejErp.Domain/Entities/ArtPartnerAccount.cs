using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ArtPartnerAccount
    {
        public int DocCode { get; set; }
        public int PartnerId { get; set; }
        public DateTime DocDate { get; set; }
        public float Dept { get; set; }
        public float Credit { get; set; }
        public string Notes { get; set; }
    }
}
