using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ImageCoordinate
    {
        public int PropertyId { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
