using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewMrsEmpBalance
    {
        public int OrignalEmp { get; set; }
        public DateTime FDate { get; set; }
        public int? VisitNumber { get; set; }
        public int? VisitCount { get; set; }
        public int? VisitDoneByAnother { get; set; }
        public int SubEmp { get; set; }
    }
}
