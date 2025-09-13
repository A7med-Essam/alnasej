using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewFaAssetStory
    {
        public int AssetDtlId { get; set; }
        public int TransId { get; set; }
        public DateTime? FDate { get; set; }
        public int? Fpost { get; set; }
        public string Description { get; set; }
        public int TypeId { get; set; }
    }
}
