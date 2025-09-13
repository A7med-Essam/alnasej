using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ManOrderHdrReceive
    {
        public int HdrId { get; set; }
        public int Id { get; set; }
        public DateTime ReceiveDate { get; set; }
        public string ReceivedBy { get; set; }
        public bool Received { get; set; }
    }
}
