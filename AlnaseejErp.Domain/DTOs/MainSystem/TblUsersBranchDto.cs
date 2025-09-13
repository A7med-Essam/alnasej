using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;
 
namespace AlnaseejErp.Domain.DTOs.MainSystem
{
   public class TblUsersBranchDto
    {
        
        [Key]
        [JsonProperty(PropertyName = "BranchId")]
        public int FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
     
       

    }
}
