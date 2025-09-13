using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewEmpsE
    {
        public int FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string FAddress { get; set; }
        public string FTelephone { get; set; }
        public string FTelephone2 { get; set; }
        public string FTelephone3 { get; set; }
        public string FJob { get; set; }
        public string FStatus { get; set; }
        public decimal? FGross { get; set; }
        public decimal? FTax { get; set; }
        public decimal? FDisc { get; set; }
        public decimal? FNet { get; set; }
        public string FDescription { get; set; }
        public string FSalaryType { get; set; }
        public bool? FGender { get; set; }
        public string FAcountNo { get; set; }
        public string FBank { get; set; }
        public DateTime? FBirth { get; set; }
        public DateTime? FHiring { get; set; }
        public string FIdno { get; set; }
        public bool FPlayer { get; set; }
        public bool FSrvcPro { get; set; }
        public string Departmet { get; set; }
        public string IqamaId { get; set; }
        public DateTime IqamaDate1 { get; set; }
        public DateTime IqamaDate2 { get; set; }
        public string PassportId { get; set; }
        public DateTime PassportDate1 { get; set; }
        public DateTime PassportDate2 { get; set; }
        public string PassportIssue { get; set; }
        public string Nationality { get; set; }
        public string MartialStatus { get; set; }
        public string NominationType { get; set; }
        public string Qualification { get; set; }
        public DateTime Graduation { get; set; }
        public string Experience { get; set; }
        public DateTime IsuranceDate { get; set; }
        public string InsuranceNo { get; set; }
        public float Commition { get; set; }
        public float CommitionVal { get; set; }
        public int WorkPrftNo { get; set; }
        public string Branch { get; set; }
        public string IdIssuer { get; set; }
        public string FEmpNameA1 { get; set; }
        public string FHrInsuranceOffice { get; set; }
        public bool LifeInsurance { get; set; }
        public DateTime ContractEnd { get; set; }
        public bool SpecialNeeds { get; set; }
        public string BloodType { get; set; }
    }
}
