using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VDwfgmappingLoan
    {
        public string EmployeeName { get; set; }
        public string EmployeeArabicName { get; set; }
        public string EmployeeJob { get; set; }
        public string EmployeearabicJob { get; set; }
        public int LoanId { get; set; }
        public DateTime FDate { get; set; }
        public decimal LoanVal { get; set; }
        public decimal InstValue { get; set; }
        public int InstCount { get; set; }
        public DateTime FirstDate { get; set; }
        public DateTime LastDate { get; set; }
        public int? TrxId { get; set; }
        public string DocumentType { get; set; }
        public string DocumentId { get; set; }
        public string Dwfgid { get; set; }
        public string Notes { get; set; }
        public string Guarantor { get; set; }
        public int Dwfstatus { get; set; }
    }
}
