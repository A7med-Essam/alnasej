using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VwAgentStatment
    {
        public int Id { get; set; }
        public int AgentId { get; set; }
        public DateTime FDate { get; set; }
        public float Credit { get; set; }
        public float Dept { get; set; }
    }
}
