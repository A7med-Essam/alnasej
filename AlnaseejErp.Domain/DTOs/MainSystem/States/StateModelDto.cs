using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.MainSystem.States
{
    public class StateModelDto
    {
        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public string Description { get; set; }
        public int CountryId { get; set; }
        public CountryDto Country { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
