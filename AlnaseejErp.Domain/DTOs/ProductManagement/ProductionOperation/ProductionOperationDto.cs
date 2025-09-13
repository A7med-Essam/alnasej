using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
   public class ProductionOperationDto
    {

        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public string Description { get; set; }
        public decimal Cost { get; set; }
        public string YoutubeLink { get; set; }
        public int ProductionLineId { get; set; }
        public string ProductionLineName { get; set; }
        public bool Active { get; set; }
        public string NumberOfPieces { get; set; }
        public string Duration { get; set; }



    }
}
