using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewVisit
    {
        public int EmpId { get; set; }
        public int CustId { get; set; }
        public bool Binded { get; set; }
        public DateTime VisitDate { get; set; }
        public long SalesOrderId { get; set; }
        public long PlanId { get; set; }
        public int DtlId { get; set; }
        public int VisitId { get; set; }
        public string Notes { get; set; }
        public bool FPost { get; set; }
        public bool Created { get; set; }
        public int VisitTypeId { get; set; }
    }
}
