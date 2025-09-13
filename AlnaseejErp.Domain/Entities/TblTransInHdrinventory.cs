using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblTransInHdrinventory
    {
        public TblTransInHdrinventory()
        {
            TblTransInDtlinventories = new HashSet<TblTransInDtlinventory>();
        }

        public int FId { get; set; }
        public int FStoreIn { get; set; }
        public int FSubStoreIn { get; set; }
        public int FSupId { get; set; }
        public int FStoreOut { get; set; }
        public int FSubStoreOut { get; set; }
        public DateTime FDate { get; set; }
        public string FDesc { get; set; }
        public bool FPosted { get; set; }
        public int FType { get; set; }
        public int FCustId { get; set; }
        public decimal FNet { get; set; }
        public DateTime FDuedate { get; set; }
        public int FUserId { get; set; }
        public float FDiscVal { get; set; }
        public float FTaxVal { get; set; }
        public float FTax2Val { get; set; }
        public int InvId { get; set; }
        public float FDiscPerc { get; set; }
        public float FTaxPerc { get; set; }
        public float FTax2Perc { get; set; }
        public int Currency { get; set; }
        public float Rate { get; set; }
        public float? NetValue { get; set; }
        public float? NetValueLocal { get; set; }
        public bool FPostedPrice { get; set; }
        public string OrderNo { get; set; }
        public bool LabRecivePost { get; set; }
        public bool LabTestPost { get; set; }
        public int JournalId { get; set; }
        public int OrderId { get; set; }
        public int ReceivInvoiceId { get; set; }
        public bool FPostedToPrice { get; set; }
        public int CreditId { get; set; }
        public int SupplimentOrderId { get; set; }
        public float TotalExpense { get; set; }
        public DateTime TransDate { get; set; }
        public int TransferDocId { get; set; }
        public float FInvValue { get; set; }
        public bool LomarRp { get; set; }

        public virtual ICollection<TblTransInDtlinventory> TblTransInDtlinventories { get; set; }
    }
}
