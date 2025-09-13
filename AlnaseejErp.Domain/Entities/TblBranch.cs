using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblBranch
    {
        public TblBranch()
        {
            ProductionSettings = new HashSet<ProductionSetting>();
            TblCashes = new HashSet<TblCash>();
            TblStores = new HashSet<TblStore>();
        }

        public int FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string FAddress { get; set; }
        public string FTelephone1 { get; set; }
        public string FTelephone2 { get; set; }
        public string FTelephone22 { get; set; }
        public string FTelephone3 { get; set; }
        public string FDescription { get; set; }
        public bool? FDeleted { get; set; }
        public int? CityId { get; set; }
        public bool? FMainBranch { get; set; }
        public bool? IsFactory { get; set; }
        public bool? IsShowRoom { get; set; }
        public bool? Active { get; set; }
        public bool? FCurBranch { get; set; }
        public int? FCompId { get; set; }
        public DateTime? FRepDate { get; set; }
        public int? FBranchId { get; set; }
        public bool? FReplicated { get; set; }
        public bool FTransed { get; set; }
        public string ExportPath { get; set; }
        public int CurrencyId { get; set; }
        public string CityName { get; set; }
        public string CountryName { get; set; }
        public string Other1 { get; set; }
        public string Other2 { get; set; }
        public string ShortName { get; set; }
        public int? Status { get; set; }
        public int? Area { get; set; }
        public int? Debarment { get; set; }
        public int? Sort { get; set; }
        public int? BranchSelect { get; set; }
        public int? UigId { get; set; }
        public string CommercialRegisterNo { get; set; }
        public string TaxNo { get; set; }
        public string LogoUrl { get; set; }
        public long CostCenterId { get; set; }

        public virtual ICollection<ProductionSetting> ProductionSettings { get; set; }
        public virtual ICollection<TblCash> TblCashes { get; set; }
        public virtual ICollection<TblStore> TblStores { get; set; }
    }
}
