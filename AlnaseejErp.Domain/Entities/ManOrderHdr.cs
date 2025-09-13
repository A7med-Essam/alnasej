using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ManOrderHdr
    {
        public ManOrderHdr()
        {
            ManOrderDtlBarcodes = new HashSet<ManOrderDtlBarcode>();
            ManOrderDtls = new HashSet<ManOrderDtl>();
        }

        public long HdrId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public int CustomerId { get; set; }
        public int TypeId { get; set; }
        public int StatusId { get; set; }
        public string FDesc { get; set; }
        public bool FPosted { get; set; }
        public int StoreId { get; set; }
        public int StoreProductionId { get; set; }
        public int LineId { get; set; }
        public int StoreOperationId { get; set; }
        public long SalesOrderId { get; set; }
        public DateTime FDate { get; set; }
        public int AccountId { get; set; }
        public bool IssuedDoc { get; set; }
        public float OrderCostStandard { get; set; }
        public float OrderCostActual { get; set; }
        public bool LomarRp { get; set; }
        public virtual TblCustomer Customer { get; set; }

        public virtual TblTransOutHdr SalesOrder { get; set; }
        public virtual ICollection<ManOrderDtlBarcode> ManOrderDtlBarcodes { get; set; }
        public virtual ICollection<ManOrderDtl> ManOrderDtls { get; set; }
    }
}
