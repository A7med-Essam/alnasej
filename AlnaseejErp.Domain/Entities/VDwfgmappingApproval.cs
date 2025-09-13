using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VDwfgmappingApproval
    {
        public int FId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeArabicName { get; set; }
        public int? ApprovalId { get; set; }
        public string ApprovalExtraDescription { get; set; }
        public DateTime? EntryDate { get; set; }
        public string DocumentId { get; set; }
        public string Dwfgid { get; set; }
        public string DocumentType { get; set; }
        public int? TrxId { get; set; }
        public string EmployeeJob { get; set; }
        public string EmployeearabicJob { get; set; }
        public int? Dwfstatus { get; set; }
    }
}
