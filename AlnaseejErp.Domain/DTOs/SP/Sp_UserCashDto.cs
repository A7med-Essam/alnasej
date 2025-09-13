using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP
{
    public class Sp_UserCashDto
    {
        [Key]
        public int fID { get; set; }
        public int UserID { get; set; }
        public int CashID { get; set; }
        public string CashNameEn { get; set; }
        public string CashNameAr { get; set; }
        public bool Bind { get; set; }
    }
}
