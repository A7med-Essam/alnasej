using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP
{
    public class Sp_UserPrivilegeDto
    {
        public int ID { get; set; }
        public int UserID { get; set; }
        public int PageID { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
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

    public class Sp_UserPrivilegePageDto
    {
        public int ID { get; set; }
        public int UserID { get; set; }
        public int PageID { get; set; }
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
