using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblBank
    {
        public TblBank()
        {
            TblBankAccounts = new HashSet<TblBankAccount>();
        }

        public int FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public int FCompCode { get; set; }
        public bool FDeleted { get; set; }

        public virtual ICollection<TblBankAccount> TblBankAccounts { get; set; }
    }
}
