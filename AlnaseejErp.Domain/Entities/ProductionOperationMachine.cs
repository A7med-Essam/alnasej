using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ProductionOperationMachine
    {
        public int ProductionOperationId { get; set; }
        public int MachineId { get; set; }
        public string Description { get; set; }
        public bool Bind { get; set; }

        public virtual ProductionOperation ProductionOperation { get; set; }
    }
}
