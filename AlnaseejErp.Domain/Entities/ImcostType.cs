using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ImcostType
    {
        public int TypeId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string Notes { get; set; }
        public int SortOrder { get; set; }
        public bool Store { get; set; }
        public bool Dist { get; set; }
        public bool TransIn { get; set; }
        public bool TransOut { get; set; }
        public bool Transfer { get; set; }
    }
}
