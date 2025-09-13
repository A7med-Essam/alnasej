using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblTransOutDtlmodelTypeDtl
    {
        public long Id { get; set; }
        public long TransDtlId { get; set; }
        public int ModelTypeDtlid { get; set; }

        public virtual TblModelTypeDetail ModelTypeDtl { get; set; }
        public virtual TblTransOutDtl TransDtl { get; set; }
    }
}
