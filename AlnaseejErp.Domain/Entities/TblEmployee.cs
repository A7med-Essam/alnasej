using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblEmployee
    {
        public TblEmployee()
        {
            ProductionOperationWorkers = new HashSet<ProductionOperationWorker>();
        }

        public int FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string FAddress { get; set; }
        public string FTelephone { get; set; }
        public string FJob { get; set; }
        public decimal? FGross { get; set; }
        public decimal? FTax { get; set; }
        public decimal? FDisc { get; set; }
        public decimal? FNet { get; set; }
        public string FDescription { get; set; }
        public bool? FDeleted { get; set; }
        public int? FShiftId { get; set; }
        public DateTime? FRepDate { get; set; }
        public int? FBranchId { get; set; }
        public bool? FReplicated { get; set; }
        public bool? FSrvcPro { get; set; }
        public string FTelephone2 { get; set; }
        public string FTelephone3 { get; set; }
        public int? FPaymentType { get; set; }
        public bool? FGender { get; set; }
        public string FAcountNo { get; set; }
        public string FBank { get; set; }
        public DateTime? FBirth { get; set; }
        public DateTime? FHiring { get; set; }
        public string FIdno { get; set; }
        public bool? FEmpType { get; set; }
        public bool? FPlayer { get; set; }
        public int? FPathId { get; set; }
        public bool? CanInsurance { get; set; }
        public bool? CanTax { get; set; }
        public int? DepartmentId { get; set; }
        public string IqamaId { get; set; }
        public DateTime? IqamaDate1 { get; set; }
        public DateTime? IqamaDate2 { get; set; }
        public string PassportId { get; set; }
        public DateTime? PassportDate1 { get; set; }
        public DateTime? PassportDate2 { get; set; }
        public string PassportIssue { get; set; }
        public int? NationalityId { get; set; }
        public int? MartialStatusId { get; set; }
        public int? NominationTypeId { get; set; }
        public string Qualification { get; set; }
        public DateTime? Graduation { get; set; }
        public string Experience { get; set; }
        public DateTime? IsuranceDate { get; set; }
        public decimal? InsuranceSalary { get; set; }
        public string IdIssuer { get; set; }
        public string SIqamaDate1 { get; set; }
        public string SIqamaDate2 { get; set; }
        public string InsuranceNo { get; set; }
        public int? WorkPrftNo { get; set; }
        public float? Commition { get; set; }
        public float? CommitionVal { get; set; }
        public int? DirectManager { get; set; }
        public int? WeekendId { get; set; }
        public int? SubEmpId { get; set; }
        public int? AllowTime { get; set; }
        public int? InsuranceOffice { get; set; }
        public DateTime? ContractEnd { get; set; }
        public bool? LifeInsurance { get; set; }
        public int? SalayType { get; set; }
        public float? BasicInsuranceEmpVal { get; set; }
        public float? ChangeInsuranceEmpVal { get; set; }
        public string MachineId { get; set; }
        public float? InsuranceShareVal { get; set; }
        public int? JobId { get; set; }
        public int? BoundId { get; set; }
        public DateTime? MilitryDate { get; set; }
        public bool? SpecialNeeds { get; set; }
        public string BloodType { get; set; }
        public string PreventInsReason { get; set; }
        public int? SectionId { get; set; }
        public int? FStatus { get; set; }
        public string FEmail { get; set; }
        public bool? FCustomerService { get; set; }
        public int? MedicalInsType { get; set; }
        public int? MedicalInsCompanion { get; set; }
        public string UniFormSize { get; set; }
        public string UniformColor { get; set; }
        public string UniformType { get; set; }
        public int? ReligionId { get; set; }
        public string FAddress2 { get; set; }
        public int? JobType { get; set; }
        public int? ChildCount { get; set; }
        public string CardNo { get; set; }
        public string FJobEn { get; set; }
        public DateTime? Idrelease { get; set; }
        public DateTime? Idend { get; set; }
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
        public int? SocialStatusId { get; set; }

        public virtual ProductionWorker ProductionWorker { get; set; }
        public virtual ICollection<ProductionOperationWorker> ProductionOperationWorkers { get; set; }
    }
}
