using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ProductionOrderStatus
    {
        public int Id { get; set; }
        public int ProductionOrderNo { get; set; }
        public string EmployeeId { get; set; }
        public bool Printed { get; set; }
        public bool IssueRaw { get; set; }
        public bool Cutted { get; set; }
        public bool Sewed { get; set; }
        public bool Checked { get; set; }
        public bool Buttons { get; set; }
        public bool Embrodery { get; set; }
        public bool Packed { get; set; }
        public bool InInventory { get; set; }
        public bool Delivered { get; set; }
    }
}
