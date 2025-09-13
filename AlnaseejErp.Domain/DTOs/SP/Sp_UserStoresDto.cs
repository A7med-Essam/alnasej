using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.Administration
{
    public class Sp_UserStoresDto
    {
        public int UserId { get; set; }
        [Key]
        public int StoreId { get; set; }
        public string StoreName { get; set; }
        public bool Bind { get; set; }
    }
}
