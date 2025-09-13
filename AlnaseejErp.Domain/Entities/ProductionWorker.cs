using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ProductionWorker
    {
        public ProductionWorker()
        {
            ProductionOperationWorkers = new HashSet<ProductionOperationWorker>();
        }

        public int WorkerId { get; set; }
        public float MonthlySalary { get; set; }
        public float WorkingHours { get; set; }
        public float CostPerHour { get; set; }
        public float PieceCost { get; set; }
        public int PieceTarget { get; set; }
        public int TargetDays { get; set; }
        public int Alternative { get; set; }
        public int WorkerCategoryId { get; set; }
        public int MachineId { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }

        public virtual TblEmployee Worker { get; set; }
        public virtual ICollection<ProductionOperationWorker> ProductionOperationWorkers { get; set; }
    }
}
