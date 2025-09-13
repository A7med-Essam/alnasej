using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class CategoryItem
    {
        public int CiId { get; set; }
        public int? CategoryId { get; set; }
        public string CiName { get; set; }
        public string CiNameA { get; set; }
        public string Code { get; set; }
        public int? Number { get; set; }
    }
}
