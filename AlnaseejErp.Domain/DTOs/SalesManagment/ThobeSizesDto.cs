using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment
{
    public class ThobeSizeDto
    {
        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public decimal NormalWidth { get; set; }
        public decimal DoubleWidth { get; set; }
    }
}
