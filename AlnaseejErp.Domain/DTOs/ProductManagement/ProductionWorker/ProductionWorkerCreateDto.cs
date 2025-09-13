using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
   public class ProductionWorkerCreateDto
    {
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
        public bool Bind { get; set; }

    }
}
