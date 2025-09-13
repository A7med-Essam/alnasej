using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ManItemForProductionModelTypeDtl
    {
        public int PkId { get; set; }
        public int? FkManItemForProductionId { get; set; }
        public int? FkModelTypeDtlId { get; set; }

        public virtual ManItemForProductionHdr FkManItemForProduction { get; set; }
        public virtual TblModelTypeDetail FkModelTypeDtl { get; set; }
    }
}
