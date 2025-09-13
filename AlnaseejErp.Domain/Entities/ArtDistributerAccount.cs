using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ArtDistributerAccount
    {
        public int Id { get; set; }
        public DateTime DocDate { get; set; }
        public int DistributerId { get; set; }
        public float DistributerValue { get; set; }
        public string Notes { get; set; }
    }
}
