using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class JaketShape
    {
        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public string Description { get; set; }
        public string Link { get; set; }
        public int UigId { get; set; }
        public string XmlValue { get; set; }
        public string MeasurementTable { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
