using AlnaseejErp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.MainSystem
{
    public class CityDto
    {
        public CityDto()
        {
            IsDeleted = false;
        }

        public int Id { get; set; }
        [Required]
        public string EnglishName { get; set; }
        [Required]
        public string ArabicName { get; set; }
        [Required]
        public string Description { get; set; }
        public int StateId { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
