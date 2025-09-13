using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblModelType
    {
        public TblModelType()
        {
            TblModelTypeDetails = new HashSet<TblModelTypeDetail>();
        }

        public int Id { get; set; }
        public int Serial { get; set; }
        public string Name { get; set; }
        public string NameA { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTime? CreationDate { get; set; }

        public virtual ICollection<TblModelTypeDetail> TblModelTypeDetails { get; set; }
    }
}
