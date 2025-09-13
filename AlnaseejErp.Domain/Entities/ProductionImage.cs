using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ProductionImage
    {
        public int Id { get; set; }
        public byte[] Img { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
