using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ProductionSetting
    {
        public int Id { get; set; }
        public int? OperationId { get; set; }
        public int? BranchId { get; set; }
        public int? StoreOut { get; set; }
        public int? SubStoreOut { get; set; }
        public int? StoreIn { get; set; }
        public int? SubStoreIn { get; set; }
        public int? StoreFinish { get; set; }
        public int? SubStoreFinish { get; set; }
        public bool? Active { get; set; }
        public bool IsDeleted { get; set; }

        public virtual TblBranch Branch { get; set; }
        public virtual ProductionOperationsType Operation { get; set; }
        public virtual TblStore StoreFinishNavigation { get; set; }
        public virtual TblStore StoreInNavigation { get; set; }
        public virtual TblStore StoreOutNavigation { get; set; }
        public virtual TblSubStore SubStoreFinishNavigation { get; set; }
        public virtual TblSubStore SubStoreInNavigation { get; set; }
        public virtual TblSubStore SubStoreOutNavigation { get; set; }
    }
}
