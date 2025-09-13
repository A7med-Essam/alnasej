using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblTransOutManProfile
    {
        public int Id { get; set; }
        public int TransId { get; set; }
        public long ItemId { get; set; }
        public int Seq { get; set; }
        public string ProfileName { get; set; }
        public bool IsDeleted { get; set; }
    }
}
