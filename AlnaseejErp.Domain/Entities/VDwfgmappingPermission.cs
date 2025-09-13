using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VDwfgmappingPermission
    {
        public int? TrxId { get; set; }
        public string DocumentType { get; set; }
        public string DocumentId { get; set; }
        public int FId { get; set; }
        public DateTime FDate { get; set; }
        public DateTime DateTimeFrom { get; set; }
        public DateTime DateTimeTo { get; set; }
        public string ApplyPolicy { get; set; }
        public int Dwfstatus { get; set; }
        public float Period { get; set; }
        public string FDesc { get; set; }
        public int EmployeesId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeArabicName { get; set; }
        public string EmployeearabicJob { get; set; }
        public string EmployeeJob { get; set; }
        public string Dwfgid { get; set; }
        public int FType { get; set; }
    }
}
