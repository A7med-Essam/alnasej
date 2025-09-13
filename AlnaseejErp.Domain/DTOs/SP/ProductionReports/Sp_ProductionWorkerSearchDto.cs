using System;
using System.ComponentModel.DataAnnotations;

namespace AlnaseejErp.Domain.DTOs.SP
{
   public class Sp_ProductionWorkerSearchDto
    { 
        [Key]
        public int ID { get; set; }
        public string ArabicName { get; set; }
        public string EnglishName { get; set; }
        public string IqamaID { get; set; }
        public float MonthlySalary { get; set; }
        public float PieceCost { get; set; }
        public int PieceTarget { get; set; }
        public float WorkingHours { get; set; }
        public float CostPerHour { get; set; }
        public int WorkerCategoryID { get; set; }
        public string CategoryEnglishName { get; set; }
        public string CategoryArabicName { get; set; }



    }
}
