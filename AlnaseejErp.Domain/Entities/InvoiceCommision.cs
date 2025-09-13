using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class InvoiceCommision
    {
        public int FInvId { get; set; }
        public DateTime FDate { get; set; }
        public float? InvoiceTotal { get; set; }
        public float? Commision { get; set; }
        public int FCustomerId { get; set; }
        public int FPlayer { get; set; }
        public bool FTransed { get; set; }
    }
}
