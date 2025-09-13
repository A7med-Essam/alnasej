using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewCashierRegister
    {
        public long CurBranchId { get; set; }
        public int DayId { get; set; }
        public int ShiftId { get; set; }
        public int EmpId { get; set; }
        public long DocId { get; set; }
        public DateTime? DocDate { get; set; }
        public long MainItemCode { get; set; }
        public long SubItemCode { get; set; }
        public double ExpenseValue { get; set; }
        public double IncomeValue { get; set; }
        public float BankDeposit { get; set; }
        public int PaymentTypeId { get; set; }
        public float TotalSales { get; set; }
        public float CashSales { get; set; }
        public float CreditSales { get; set; }
        public float DiscountSalesValue { get; set; }
        public float SalesReturn { get; set; }
        public float? NetSales { get; set; }
        public float SalesReturnCash { get; set; }
        public float SalesReturnCredit { get; set; }
        public float? NetSalesCash { get; set; }
        public float? NetSalesCredit { get; set; }
        public int TypeId { get; set; }
    }
}
