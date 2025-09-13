using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblItemsType
    {
        public int Fid { get; set; }
        public string Fname { get; set; }
        public string FnameA { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
