using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class CardCount
    {
        public int? CardsCount { get; set; }
        public int TransactionHdrId { get; set; }
        public DateTime FDate { get; set; }
        public string FDesc { get; set; }
        public int TypeId { get; set; }
        public bool FPostedVerified { get; set; }
    }
}
