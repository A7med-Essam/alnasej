using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.Administration.UserPrivileges
{
    public class UserPrivilegeDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int PageId { get; set; }
        public bool NewFunction { get; set; }
        public bool EditFunction { get; set; }
        public bool SaveFunction { get; set; }
        public bool PostFunction { get; set; }
        public bool DeleteFunction { get; set; }
        public bool CancelFunction { get; set; }
        public bool SearchFunction { get; set; }
        public bool PrintFunction { get; set; }
        public bool RejectFunction { get; set; }
    }
}
