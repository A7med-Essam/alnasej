using AlnaseejErp.Domain.Entities;
using System.Collections.Generic;

namespace AlnaseejErp.Domain.DTOs.SalesManagment
{
    public class SizeManSearchDtlDto
    {
        public int FTransId { get; set; }
        public long FItemId { get; set; }
        public float FQuantity { get; set; }
        public string ItemDesc { get; set; }
        public string ItemDescAr { get; set; }


    }
}
