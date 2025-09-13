using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblModelTypeDetail
    {
        public TblModelTypeDetail()
        {
            ManItemForProductionModelTypeDtls = new HashSet<ManItemForProductionModelTypeDtl>();
            TblTransOutDtlmodelTypeDtls = new HashSet<TblTransOutDtlmodelTypeDtl>();
        }

        public int Id { get; set; }
        public int Serial { get; set; }
        public int ModelTypeId { get; set; }
        public string Name { get; set; }
        public string NameA { get; set; }
        public string ImageUrl { get; set; }
        public string XmlValue { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTime? CreationDate { get; set; }

        public virtual TblModelType ModelType { get; set; }
        public virtual ICollection<ManItemForProductionModelTypeDtl> ManItemForProductionModelTypeDtls { get; set; }
        public virtual ICollection<TblTransOutDtlmodelTypeDtl> TblTransOutDtlmodelTypeDtls { get; set; }
    }
}
