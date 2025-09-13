using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ProductionOperationComponent
    {
        public int ProductionOperationId { get; set; }
        public int ThobeComponentId { get; set; }
        public string Description { get; set; }
        public bool Bind { get; set; }
    }
}
