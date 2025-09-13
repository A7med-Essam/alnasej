using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ImItemUnitFeature
    {
        public int Id { get; set; }
        public long FItemId { get; set; }
        public string FBarCode { get; set; }
        public int FUnitId { get; set; }
        public int FeatureId { get; set; }
        public bool App { get; set; }
        public int InventoryStatusId { get; set; }
        public int FStoreId { get; set; }
        public float FQuantity { get; set; }
        public string Mm { get; set; }
        public string Yy { get; set; }
        public string ItemSize { get; set; }
        public string Labour { get; set; }
        public string Ref1 { get; set; }
        public string Ref2 { get; set; }
        public string ItemWeight { get; set; }

        public virtual TblItem FItem { get; set; }
        public virtual TblSlsUnit FUnit { get; set; }
        public virtual ImFeature Feature { get; set; }
    }
}
