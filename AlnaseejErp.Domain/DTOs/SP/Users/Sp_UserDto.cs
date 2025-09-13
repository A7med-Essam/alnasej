using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.Users
{
    public class Sp_UserDto
    {
        [Key]
        public int USERID { get; set; }
        public string USERNAME { get; set; }
        public string PASSWORD { get; set; }
        public int? STATUSID { get; set; }
        public int? GROUPID { get; set; }
        public string GroupNameEn { get; set; }
        public string GroupNameAr { get; set; }
        public DateTime LASTLOGINTIME { get; set; }
        public int KADIID { get; set; }
        public int UIG_ID { get; set; }
        public double? USERPREPAID { get; set; }
        public double? USERDISCOUNT { get; set; }
        public int? EmployeeID { get; set; }
        public string EmployeeNameEn { get; set; }
        public string EmployeeNameAr { get; set; }
        public int? BranchID { get; set; }
        public string BranchNameEn { get; set; }
        public string BranchNameAr { get; set; }
        public bool? Play { get; set; }
        public string FullName { get; set; }
        public int? Lang { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
