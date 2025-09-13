using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.TransIN
{
    public class PrintInvoiceDto
    {
        public int FId { get; set; }
        public DateTime? FDate { get; set; }
        public string BranchName { get; set; }
        public string StoreName { get; set; }
        public string FDesc { get; set; }
        public string SupplierName { get; set; }
        public long SupplierInvoiceNo { get; set; }
        public int JournalId { get; set; }
        public decimal FInvTotal { get; set; }
        public decimal FDiscVal { get; set; }
        public decimal FNet { get; set; }
        public decimal FTaxVal { get; set; }
        public decimal FInvValue { get; set; }       

        public List<TransactionINDtlDto> TransactionInDtlDtos { get; set; }
    }
}
