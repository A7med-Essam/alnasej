using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.MainSystem.Cities
{
    public class CityModelDto
    {
        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public string Description { get; set; }
        public int StateId { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
        public StateDto StateDto { get; set; }
    }
}
