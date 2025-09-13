using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.MainSystem.AccountGroups
{
    public class AccountGroupsDto
    {
        public int Id { get; set; }
        [Required]
        public string EnglishName { get; set; }
        [Required]
        public string ArabicName { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }

    }
}
