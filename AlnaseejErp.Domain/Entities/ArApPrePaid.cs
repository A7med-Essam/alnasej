using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ArApPrePaid
    {
        public int Id { get; set; }
        public DateTime FDate { get; set; }
        public int CustId { get; set; }
        public int SuppId { get; set; }
        public int EmpId { get; set; }
        public double Val { get; set; }
        public int FCurCode { get; set; }
        public short Type { get; set; }
        public string Notes { get; set; }
        public bool Posted { get; set; }
        public float Used { get; set; }
        public float Returned { get; set; }
        public double Remain { get; set; }
        public int PayType { get; set; }
        public int BranchId { get; set; }
        public int CashId { get; set; }
        public int BankId { get; set; }
        public string AccountId { get; set; }
        public decimal Rate { get; set; }
        public int ContractId { get; set; }
        public int FilmId { get; set; }
        public int AgentId { get; set; }
        public int SalesOrderNo { get; set; }
        public int ProdTypeId { get; set; }
        public int CustomerId { get; set; }
        public float SharePercent { get; set; }
        public float PartnerValue { get; set; }
        public int DistributerId { get; set; }
        public float DistributerPercent { get; set; }
        public float DistributerValue { get; set; }
        public float CopyAdvAmount { get; set; }
        public float DistruputionExpense { get; set; }
        public float NetValue { get; set; }
        public float DistributionType1 { get; set; }
        public float DistributionType2 { get; set; }
        public bool IncludeLoan { get; set; }
        public float LoanAmount { get; set; }
        public int PartnerId { get; set; }
        public int SalesManId { get; set; }
        public string CheckNo { get; set; }
        public DateTime FDueDate { get; set; }
        public int CheckReceiptId { get; set; }
        public int StatusId { get; set; }
        public int HdrId { get; set; }
        public string CheckId { get; set; }
        public bool ToWallet { get; set; }
        public double? LocalValue { get; set; }
        public string ToBank { get; set; }
        public int ManSalesOrder { get; set; }
        public int CreditCardType { get; set; }
        public float TxtCcExpense { get; set; }
        public DateTime AuditDate { get; set; }
        public bool LomarRp { get; set; }
        public int CurBranchId { get; set; }
        public int BankAccountFacilityId { get; set; }
        public int JournalId { get; set; }
        public string Lcnumber { get; set; }
        public int Fuid { get; set; }
        public int ManSalesOrderReady { get; set; }
    }
}
