using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewlabourCost
    {
        public int SmallJobCode { get; set; }
        public float ManHour { get; set; }
        public float? Hours { get; set; }
        public int BigJobCode { get; set; }
    }
}
