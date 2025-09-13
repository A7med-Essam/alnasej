using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewFaAssetsPlace
    {
        public int AssetDtlId { get; set; }
        public int PlaceId { get; set; }
        public int Type { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
    }
}
