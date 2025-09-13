using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement
{
    public class TransInDtlDto
    {
        public int FTransId { get; set; }
        public long FItemId { get; set; }
        public float FQuantity { get; set; }
        public decimal FPrice { get; set; }
        public string FDesc { get; set; }
        public float FDisc { get; set; }
        public float FDiscValue { get; set; }
        public int Serial { get; set; }
        public int FUnitId { get; set; }
        public float? Total { get; set; }
        public DateTime FExpDate { get; set; }
        public decimal FRate { get; set; }
        public decimal? FNet { get; set; }


    }
}
