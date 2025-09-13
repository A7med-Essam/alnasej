using System;
using System.ComponentModel.DataAnnotations;

namespace AlnaseejErp.Domain.DTOs.SP
{
   public class Sp_ProductionWorkerOrderDto
    { 
        [Key]
        public int OrderID { get; set; }
        public int WorkerID { get; set; }
        public string ArabicName { get; set; }
        public string EnglishName { get; set; }
        public DateTime TransactionDate { get; set; }
        public int IqamaID { get; set; }
        public int ModelNo { get; set; }
        public decimal PieceCost { get; set; }
        public string ModelEnglishName { get; set; }
        public string ModelArabicName { get; set; }
        public int Quantity { get; set; }
        public decimal TotalValue { get; set; }




    }
}
