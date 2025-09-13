using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewOffersOnInv
    {
        public int FInvId { get; set; }
        public DateTime FDate { get; set; }
        public int FType { get; set; }
        public bool HasInvOffer { get; set; }
        public bool HasItemOffer { get; set; }
    }
}
