using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.MainSystem
{
    public class CustomerSearchDto
    {
        [DefaultValue(0)]
        public int CustomerCodeEqual { get; set; }
        [DefaultValue(0)]
        public int CustomerCodeNotEqual { get; set; }
        [DefaultValue(0)]
        public int CustomerCodeGreaterThan { get; set; }
        [DefaultValue(int.MaxValue)]
        public int CustomerCodeSmallerThan { get; set; }
        [DefaultValue(0)]
        public int CustomerCodeGreaterThanOrEqual { get; set; }
        [DefaultValue(int.MaxValue)]
        public int CustomerCodeSmallerThanOrEqual { get; set; } 
        [DefaultValue(false)]
        public bool CustomerCodeisNull { get; set; }

    }
}
