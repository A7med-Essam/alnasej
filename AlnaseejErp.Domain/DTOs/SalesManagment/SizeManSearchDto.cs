using AlnaseejErp.Domain.Entities;
using System.Collections.Generic;

namespace AlnaseejErp.Domain.DTOs.SalesManagment
{
    public class SizeManSearchDto
    {
        public int FId { get; set; }
        public int FCustId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }

        public virtual ICollection<TblCustomer> TblCustomers { get; set; }


    }
}
