using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ProductionOperationsType
    {
        public ProductionOperationsType()
        {
            ProductionSettings = new HashSet<ProductionSetting>();
        }

        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }

        public virtual ICollection<ProductionSetting> ProductionSettings { get; set; }
    }
}
