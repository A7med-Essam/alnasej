using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblStore
    {
        public TblStore()
        {
            ProductionSettingStoreFinishNavigations = new HashSet<ProductionSetting>();
            ProductionSettingStoreInNavigations = new HashSet<ProductionSetting>();
            ProductionSettingStoreOutNavigations = new HashSet<ProductionSetting>();
            TblSubStores = new HashSet<TblSubStore>();
        }

        public int FId { get; set; }
        public int FBranchId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string FDescription { get; set; }
        public bool FHallView { get; set; }
        public bool FDeleted { get; set; }
        public DateTime FRepDate { get; set; }
        public bool FReplicated { get; set; }
        public int FBranchCode { get; set; }
        public bool FPosted { get; set; }
        public bool FTransed { get; set; }
        public long AccId { get; set; }
        public string UserCode { get; set; }
        public int CostingType { get; set; }
        public int StoreTypeId { get; set; }

        public virtual TblBranch FBranch { get; set; }
        public virtual ICollection<ProductionSetting> ProductionSettingStoreFinishNavigations { get; set; }
        public virtual ICollection<ProductionSetting> ProductionSettingStoreInNavigations { get; set; }
        public virtual ICollection<ProductionSetting> ProductionSettingStoreOutNavigations { get; set; }
        public virtual ICollection<TblSubStore> TblSubStores { get; set; }
    }
}
