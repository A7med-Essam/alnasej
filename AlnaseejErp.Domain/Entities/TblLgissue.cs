using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblLgissue
    {
        public int FId { get; set; }
        public string Lgnumber { get; set; }
        public string BankAccountUserCode { get; set; }
        public long AccountId { get; set; }
        public int BankId { get; set; }
        public string BankAccountId { get; set; }
        public int ClassificationId { get; set; }
        public int GroupId { get; set; }
        public int TypeId { get; set; }
        public int CustomerId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public float FValue { get; set; }
        public int CurrencyId { get; set; }
        public float ExchangeRate { get; set; }
        public bool Covered { get; set; }
        public float CoveragePercent { get; set; }
        public float Expenses { get; set; }
        public long ExpenseAccountId { get; set; }
        public string FDesc { get; set; }
        public bool TurnBack { get; set; }
        public bool Posted { get; set; }
        public float? LocalValue { get; set; }
        public float Commission { get; set; }
        public float CashMargin { get; set; }
        public int FacilitiesId { get; set; }
        public int SupplierId { get; set; }
    }
}
