using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ProductionOperation
    {
        public ProductionOperation()
        {
            ProductionOperationMachines = new HashSet<ProductionOperationMachine>();
            ProductionOperationWorkers = new HashSet<ProductionOperationWorker>();
        }

        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public string Description { get; set; }
        public decimal Cost { get; set; }
        public string YoutubeLink { get; set; }
        public int ProductionLineId { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }

        public virtual ProductionLine ProductionLine { get; set; }
        public virtual ICollection<ProductionOperationMachine> ProductionOperationMachines { get; set; }
        public virtual ICollection<ProductionOperationWorker> ProductionOperationWorkers { get; set; }
    }
}
