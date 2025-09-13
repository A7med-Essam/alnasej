using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class LzritemHistory
    {
        public string BarCode { get; set; }
        public int FTransId { get; set; }
        public int FStoreId { get; set; }
        public string FItemId { get; set; }
        public DateTime FDate { get; set; }
        public string Notes { get; set; }
        public bool Posted { get; set; }
        public int TypeId { get; set; }
    }
}
