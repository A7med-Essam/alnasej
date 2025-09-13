using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class City
    {
        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public string Description { get; set; }
        public int StateId { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }

        public virtual State State { get; set; }
    }
}
