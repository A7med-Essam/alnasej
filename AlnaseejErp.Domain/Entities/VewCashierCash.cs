using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewCashierCash
    {
        public int DayId { get; set; }
        public int FInvId { get; set; }
        public int EmpId { get; set; }
        public DateTime FDate { get; set; }
        public double FValue { get; set; }
        public decimal ReturnedValue { get; set; }
        public int NonCashReturn { get; set; }
        public decimal CreditReturnedValue { get; set; }
        public string FDescription { get; set; }
        public int TypeId { get; set; }
        public double? Cash { get; set; }
        public float? CreditCard { get; set; }
        public float VoucherValue { get; set; }
        public string CrdtCardApprovalNo { get; set; }
        public int CrdtCardType { get; set; }
        public int VoucherItem { get; set; }
        public int ShiftId { get; set; }
        public double? TotalCash { get; set; }
        public float? TotalCredit { get; set; }
        public int VoucherSerial { get; set; }
        public decimal CloseCash { get; set; }
        public float CloseCredit { get; set; }
    }
}
