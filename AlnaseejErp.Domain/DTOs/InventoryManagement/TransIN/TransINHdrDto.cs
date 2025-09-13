using AlnaseejErp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement
{
    public class TransINHdrDto
    {
        public int FId { get; set; }
        public int ReceivInvoiceId { get; set; }
        public int BranchId { get; set; }
        public int FStoreIn { get; set; }
        public int FSubStoreIn { get; set; }
        public DateTime? FDate { get; set; }
        public string FDesc { get; set; }
        public int FSupId { get; set; }
        public string SupplierReceivingNo { get; set; }
        public int CashId { get; set; }
        public string AccountNo { get; set; }
        public int FType { get; set; }
        public bool FPosted { get; set; }
        public int SupplimentOrderId { get; set; }
        public bool chkPriceWithoutVat { get; set; }
        public bool chkPriceWithVat { get; set; }
        public bool chkWithoutVat { get; set; }
        public decimal FInvTotal { get; set; }
        public decimal? NetValue { get; set; }
        public decimal FInvValue { get; set; }
        public float FDiscPerc { get; set; }
        public decimal FDiscVal { get; set; }
        public float FTaxPerc { get; set; }
        public decimal FTaxVal { get; set; }
        public long SupplierInvoiceNo { get; set; }
        public int PurcahseOrderNo { get; set; }
        public ICollection<TransInDtlDto> TblTransInDtlDtos { get; set; }
    }
}