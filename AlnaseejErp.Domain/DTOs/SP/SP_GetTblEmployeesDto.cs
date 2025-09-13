using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP
{
  public  class SP_GetTblEmployeesDto
    {

        [Key]
        public int fID { get; set; }
        public string fName { get; set; }
        public string fNameA { get; set; }
        public int? fBranchID { get; set; }
        public string BranchNameEn { get; set; }
        public string BranchNameAr { get; set; }
        public int? DepartmentID { get; set; }
        public string DepartmentNameEn { get; set; }
        public string DepartmentNameAr { get; set; }
        public int? SectionID { get; set; }
        public string SectionNameEn { get; set; }
        public string SectionNameAr { get; set; }
        public string fAddress { get; set; }
        public string fTelephone { get; set; }
        public string fJob { get; set; }
        public decimal? fGross { get; set; }
        public decimal? fTax { get; set; }
        public decimal? fDisc { get; set; }
        public decimal? fNet { get; set; }
        public string fDescription { get; set; }
        public bool? fDeleted { get; set; }
        public int? fShiftID { get; set; }
        public DateTime? fRepDate { get; set; }
        public bool? fReplicated { get; set; }
        public bool? fSrvcPro { get; set; }
        public string fTelephone2 { get; set; }
        public string fTelephone3 { get; set; }
        public int? fPaymentType { get; set; }
        public bool? fGender { get; set; }
        public string fAcountNo { get; set; }
        public string fBank { get; set; }
        public DateTime? fBirth { get; set; }
        public DateTime? fHiring { get; set; }
        public string fIDNo { get; set; }
        public bool? fEmpType { get; set; }
        public bool? fPlayer { get; set; }
        public int? fPathID { get; set; }
        public bool? CanInsurance { get; set; }
        public bool? CanTax { get; set; }
        public string IqamaID { get; set; }
        public DateTime? IqamaDate1 { get; set; }
        public DateTime? IqamaDate2 { get; set; }
        public string PassportID { get; set; }
        public DateTime? PassportDate1 { get; set; }
        public DateTime? PassportDate2 { get; set; }
        public string PassportIssue { get; set; }
        public int? NationalityID { get; set; }
        public int? MartialStatusID { get; set; }
        public int? NominationTypeID { get; set; }
        public string Qualification { get; set; }
        public DateTime? Graduation { get; set; }
        public string Experience { get; set; }
        public DateTime? IsuranceDate { get; set; }
        public decimal? InsuranceSalary { get; set; }
        public string ID_Issuer { get; set; }
        public string sIqamaDate1 { get; set; }
        public string sIqamaDate2 { get; set; }
        public string InsuranceNo { get; set; }
        public int? WorkPrftNo { get; set; }
        public float? Commition { get; set; }
        public float? CommitionVal { get; set; }
        public int? DirectManager { get; set; }
        public int? WeekendID { get; set; }
        public int? SubEmpID { get; set; }
        public int? AllowTime { get; set; }
        public int? InsuranceOffice { get; set; }
        public DateTime? ContractEnd { get; set; }
        public bool? LifeInsurance { get; set; }
        public int? SalayType { get; set; }
        public float? BasicInsuranceEmpVal { get; set; }
        public float? ChangeInsuranceEmpVal { get; set; }
        public string MachineID { get; set; }
        public float? InsuranceShareVal { get; set; }
        public int? JobID { get; set; }
        public int? BoundID { get; set; }
        public DateTime? MilitryDate { get; set; }
        public bool? SpecialNeeds { get; set; }
        public string BloodType { get; set; }
        public string PreventInsReason { get; set; }
        public int? fStatus { get; set; }
        public string fEmail { get; set; }
        public bool? fCustomerService { get; set; }
        public int? MedicalInsType { get; set; }
        public int? MedicalInsCompanion { get; set; }
        public string UniFormSize { get; set; }
        public string UniformColor { get; set; }
        public string UniformType { get; set; }
        public int? ReligionID { get; set; }
        public string fAddress2 { get; set; }
        public int? JobType { get; set; }
        public int? ChildCount { get; set; }
        public string CardNO { get; set; }
        public string fJobEn { get; set; }
        public DateTime? IDRelease { get; set; }
        public DateTime? IDEnd { get; set; }
        public int? TestPeriod { get; set; }
        public DateTime? HiringRenew { get; set; }
        public float? WorkHour { get; set; }
        public float? HourCost { get; set; }
        public int? AttendanceSetting { get; set; }
        public DateTime? MedicalExpireDate { get; set; }
        public int? CityOfficeFileNo { get; set; }
        public int? OfficeFileNo { get; set; }
        public int? ContractPeriod { get; set; }
        public int? VacationPeriod { get; set; }
        public int? SocialStatusID { get; set; }
    }
}
