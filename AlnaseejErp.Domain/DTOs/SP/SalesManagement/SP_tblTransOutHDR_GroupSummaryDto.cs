using System.ComponentModel.DataAnnotations;

namespace AlnaseejErp.Domain.DTOs.SP.SalesManagement
{
    public class SP_tblTransOutHDR_GroupSummaryDto
    {
        [Key]
        public long GroupID { get; set; }
        public string GroupNameAr { get; set; }
        public string GroupNameEn { get; set; }
        public double OutMaterialQuantity { get; set; }
        public double InMaterialQuantity { get; set; }
    }
}