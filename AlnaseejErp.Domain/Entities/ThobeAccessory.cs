using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ThobeAccessory
    {
        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public int Quantity { get; set; }
        public string Link { get; set; }
        public double Price { get; set; }
        public int UigId { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
