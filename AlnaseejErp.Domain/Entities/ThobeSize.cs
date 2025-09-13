using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ThobeSize
    {
        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public decimal NormalWidth { get; set; }
        public decimal DoubleWidth { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
