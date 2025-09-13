using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ProductionLineOperation
    {
        public int ProductionLineId { get; set; }
        public int OperationId { get; set; }
        public string Description { get; set; }
        public bool Bind { get; set; }
    }
}
