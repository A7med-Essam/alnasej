using System;
using System.ComponentModel.DataAnnotations;

namespace AlnaseejErp.Domain.DTOs.SP
{
    public class Sp_tblTransOutDTL_SelectEmbroideryDto
    {
        [Key]
        public long fTransID { get; set; }
        public long fItemID { get; set; }
        public string ItemNameAR { get; set; }
        public string ItemNameEN { get; set; }
        public decimal fQuantity { get; set; }
        public string ModelDesc { get; set; }
        public string ItemDesc { get; set; }
        public string ItemDescAr { get; set; }
        public int FTatreezOptionID { get; set; }
        public float Price { get; set; }
        public string Options { get; set; }
        public string DescOption { get; set; }
        public decimal TotalQuantity { get; set; }


    }
}
