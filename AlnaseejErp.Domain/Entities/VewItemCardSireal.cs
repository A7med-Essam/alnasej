using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewItemCardSireal
    {
        public int FInvId { get; set; }
        public int FItemId { get; set; }
        public int FeatureId { get; set; }
        public string Sn { get; set; }
        public DateTime FDate { get; set; }
        public int FType { get; set; }
        public int FStoreId { get; set; }
        public int FSubStoreId { get; set; }
    }
}
