using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement
{
    public class TransOutHdrDTlDto
    {
        public long FId { get; set; }
        public int FCustId { get; set; }
        public int AgentId { get; set; }
        public float FInvValue { get; set; }
        public float DiscPercent { get; set; }
        public float DiscValue { get; set; }
        public decimal fTotal { get; set; }
        public int Brantrans { get; set; }
        public double Val { get; set; }
        public ICollection<TransOutDtlDto> TransOutDtlDtos { get; set; }
    }
}
