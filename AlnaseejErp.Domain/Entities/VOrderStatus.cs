using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VOrderStatus
    {
        public int FId { get; set; }
        public string FName { get; set; }
        public DateTime FDate { get; set; }
        public string Fdemand { get; set; }
        public DateTime FExecDate { get; set; }
        public decimal FCost { get; set; }
        public string LoadingName { get; set; }
        public string SupplierName { get; set; }
        public string FnameA { get; set; }
        public string LoadingNameA { get; set; }
        public string SupplierNameA { get; set; }
        public string Periority { get; set; }
        public string Duration { get; set; }
        public string OrderStatus { get; set; }
        public string PeriorityA { get; set; }
        public string DurationA { get; set; }
        public string OrderStatusValueA { get; set; }
        public string FdurationValue { get; set; }
        public string FdurationValueA { get; set; }
        public int? OrderCount { get; set; }
        public DateTime? LastOrderDemand { get; set; }
        public string OrderStatusId { get; set; }
    }
}
