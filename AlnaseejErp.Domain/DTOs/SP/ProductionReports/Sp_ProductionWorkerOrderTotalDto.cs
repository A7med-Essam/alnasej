using System;
using System.ComponentModel.DataAnnotations;

namespace AlnaseejErp.Domain.DTOs.SP
{
   public class Sp_ProductionWorkerOrderTotalDto
    {
               
        [Key]
       
        public int WorkerID { get; set; }
        public string ArabicName { get; set; }
        public string EnglishName { get; set; }
        public float MonthlySalary { get; set; }
        public float WorkerPieceCost { get; set; }
        public float PieceTarget { get; set; }
        public float  TargetDays { get; set; }
        public int IqamaID { get; set; }
        public int ModelNo { get; set; }
        public float PieceCost { get; set; }
        public string ModelEnglishName { get; set; }
        public string ModelArabicName { get; set; }
        public float Quantity { get; set; }
        public float TotalValue { get; set; }


    }
}
