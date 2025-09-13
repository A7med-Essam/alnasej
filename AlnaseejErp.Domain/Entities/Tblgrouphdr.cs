using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class Tblgrouphdr
    {
        public int Groupid { get; set; }
        public string Groupname { get; set; }
        public string Groupnamearabic { get; set; }
        public string Decription { get; set; }
        public string Descriptionarabic { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
