using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblSubStore
    {
        public TblSubStore()
        {
            ProductionSettingSubStoreFinishNavigations = new HashSet<ProductionSetting>();
            ProductionSettingSubStoreInNavigations = new HashSet<ProductionSetting>();
            ProductionSettingSubStoreOutNavigations = new HashSet<ProductionSetting>();
        }

        public int FSubStoreCode { get; set; }
        public string FSubStoreName { get; set; }
        public string FSubStoreNameA { get; set; }
        public int FBranchCode { get; set; }
        public int FStoreCode { get; set; }
        public string FDescription { get; set; }
        public bool FDeleted { get; set; }
        public DateTime FRepDate { get; set; }
        public int FBranchId { get; set; }
        public bool FReplicated { get; set; }
        public bool FTransed { get; set; }
        public bool IsSystem { get; set; }

        public virtual TblStore FStoreCodeNavigation { get; set; }
        public virtual ICollection<ProductionSetting> ProductionSettingSubStoreFinishNavigations { get; set; }
        public virtual ICollection<ProductionSetting> ProductionSettingSubStoreInNavigations { get; set; }
        public virtual ICollection<ProductionSetting> ProductionSettingSubStoreOutNavigations { get; set; }
    }
}
