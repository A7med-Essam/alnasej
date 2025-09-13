using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VDwfgmappingVacancy
    {
        public int? TrxId { get; set; }
        public string DocumentType { get; set; }
        public string DocumentId { get; set; }
        public int FId { get; set; }
        public DateTime FDate1 { get; set; }
        public DateTime FDate2 { get; set; }
        public string FDesc { get; set; }
        public int VacTypeId { get; set; }
        public string Vacrate { get; set; }
        public string VacrateA { get; set; }
        public string Dwfgid { get; set; }
        public string VacTypeName { get; set; }
        public string VactypeNameA { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeArabicName { get; set; }
        public string EmployeearabicJob { get; set; }
        public string EmployeeJob { get; set; }
        public int Dwfstatus { get; set; }
        public string DwfstatusDescription { get; set; }
    }
}
