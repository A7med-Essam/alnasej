using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblTransReturnDtlCosting
    {
        public int FTransId { get; set; }
        public int TransInid { get; set; }
        public int StoreId { get; set; }
        public long FItemId { get; set; }
        public DateTime FExpDate { get; set; }
        public int FeatureId { get; set; }
        public float Quantity { get; set; }
        public float TotalCost { get; set; }
        public float Rate { get; set; }
        public float FLastQuantity { get; set; }

        public virtual TblTransReturnHdr FTrans { get; set; }
    }
}
