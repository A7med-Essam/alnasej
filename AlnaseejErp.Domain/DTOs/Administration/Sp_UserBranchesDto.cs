using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.Administration
{
    public class Sp_UserBranchesDto
    {
        
        [JsonProperty(PropertyName = "BranchNameEn")]
        public string BranchNameEn { get; set; }
        [JsonProperty(PropertyName = "BranchNameAr")]
        public string BranchNameAr { get; set; }
        public int UserId { get; set; }
        [Key]
        public int BranchId { get; set; }
        public int fID { get; set; }
        public bool Bind { get; set; }
    }
}
