using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblFunction
    {
        public TblFunction()
        {
            TblLevelFunctions = new HashSet<TblLevelFunction>();
        }

        public int FFunctionId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string FDesc { get; set; }

        public virtual ICollection<TblLevelFunction> TblLevelFunctions { get; set; }
    }
}
