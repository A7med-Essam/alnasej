using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewIssueDocument
    {
        public int SalesOrderNo { get; set; }
        public int IssueDoc { get; set; }
        public DateTime DocDate { get; set; }
        public int AgentId { get; set; }
        public int? ItemCount { get; set; }
        public double? Qtotal { get; set; }
        public int CustoemrId { get; set; }
        public int FStoreOut { get; set; }
        public int FSubStoreOut { get; set; }
    }
}
