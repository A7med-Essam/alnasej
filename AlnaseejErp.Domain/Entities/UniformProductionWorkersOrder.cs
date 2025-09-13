using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class UniformProductionWorkersOrder
    {
        public int TransId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Description { get; set; }
        public bool Posted { get; set; }
        public DateTime PostedDate { get; set; }
    }
}
