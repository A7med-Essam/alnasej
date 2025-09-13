using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ArtCloseAccount
    {
        public int DocNo { get; set; }
        public DateTime DocDate { get; set; }
        public int Revenue { get; set; }
        public float? Expense { get; set; }
        public int ContractId { get; set; }
        public int FilmId { get; set; }
        public int TypeId { get; set; }
    }
}
