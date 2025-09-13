using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ThobeComponent
    {
        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public string Description { get; set; }
        public decimal Cost { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
