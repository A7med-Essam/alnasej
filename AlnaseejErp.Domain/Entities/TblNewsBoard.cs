using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblNewsBoard
    {
        public int FId { get; set; }
        public int UserId { get; set; }
        public DateTime SendDate { get; set; }
        public string Message { get; set; }
    }
}
