using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder
{
    public class PostCashReceiptDto
    {
        [Required(ErrorMessage = "FDate is required.")]
        public DateTime FDate { get; set; }

        [Required(ErrorMessage = "NetPrice is required.")]
        public double NetPrice { get; set; }

        [Required(ErrorMessage = "CustomerID is required.")]
        public int CustomerID { get; set; }

        [Required(ErrorMessage = "Value is required.")]
        public float Value { get; set; }

        [Required(ErrorMessage = "FID is required.")]
        public int FID { get; set; }

        [Required(ErrorMessage = "CashType is required.")]
        public int CashType { get; set; }
    }

    public class CashReceiptDto
    {
        public string FDate { get; set; }
        public string AuditDate { get; set; }
        public int CustomerID { get; set; }
        public int BranchID { get; set; }
        public int CashID { get; set; }
        public int KadiID { get; set; }
        public int FID { get; set; }
        public string PayAccount { get; set; }
        public int CustomerAccountID { get; set; }
        public float Value { get; set; }
        public int CashType { get; set; }
        public string FNote { get; set; }
        public string CashReceiptText { get; set; }
        public string SalesOrderText { get; set; }
        public int UserID { get; set; }
    }
}
