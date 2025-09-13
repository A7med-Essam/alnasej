using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblCommonExpression
    {
        public int Id { get; set; }
        public int ExpressionId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public int CategoryId { get; set; }
    }
}
