using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ProductionOperationWorker
    {
        public int Id { get; set; }
        public int ProductionOperationId { get; set; }
        public int WorkerId { get; set; }
        public string Description { get; set; }
        public bool Bind { get; set; }
        public bool? Active { get; set; }
        public bool IsDeleted { get; set; }

        public virtual ProductionOperation ProductionOperation { get; set; }
        public virtual TblEmployee Worker { get; set; }
        public virtual ProductionWorker WorkerNavigation { get; set; }
    }
}
