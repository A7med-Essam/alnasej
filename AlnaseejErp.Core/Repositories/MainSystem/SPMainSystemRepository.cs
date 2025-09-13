using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.MainSystem
{
    public class SPMainSystemRepository : ISPMainSystemRepository
    {
        private readonly ERP_TestContext _context;

        public SPMainSystemRepository(ERP_TestContext context)
        {
            _context = context;
        }

        public async Task<PaginationObject<SP_HrDepartmentsDto>> GetAllDepartments(int pageId, int take)
        {
            try
            {



                string StoredNamecount = "SP_HrDepartments_Count";
                var Count = _context.Set<IntReturnDto>()
                    .FromSqlRaw(StoredNamecount)
                    .AsEnumerable()
                    .First().Value;
                object[] parameters = { take, pageId - 1 };

                var StoredName = "SP_HrDepartments {0},{1}";
                var PagesFieldsList = _context.Set<SP_HrDepartmentsDto>().FromSqlRaw<SP_HrDepartmentsDto>(StoredName, parameters).AsEnumerable()
                    .Select(o => new SP_HrDepartmentsDto()
                    {
                        ArabicName = o.ArabicName,
                        Active = o.Active,
                        BranchID = o.BranchID,
                        BrancheName = o.BrancheName,
                        BrancheNameA = o.BrancheNameA,
                        Description = o.Description,
                        EnglishName = o.EnglishName,
                        ID = o.ID,
                        IsDeleted = o.IsDeleted,
                    });
                return Shared.Helpers.PaginationHelper.Create(PagesFieldsList.AsQueryable(), pageId, take);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<PaginationObject<SP_GetTblEmployeesDto>> GetAllEmployees(int pageId, int take)
        {
            try
            {



                //string StoredNamecount = "SP_GetTblEmployees_Count";
                //var Count = _context.Set<IntReturnDto>()
                //    .FromSqlRaw(StoredNamecount)
                //    .AsEnumerable()
                //    .First().Value;
                object[] parameters = { take, pageId - 1 };

                var StoredName = "SP_GetTblEmployees {0},{1}";
                var EmployeesList = _context.Set<SP_GetTblEmployeesDto>().FromSqlRaw<SP_GetTblEmployeesDto>(StoredName, parameters).AsEnumerable()
                    .Select(o => new SP_GetTblEmployeesDto()
                    {
                        fID = o.fID,
                        fName = o.fName,
                        fNameA = o.fNameA,
                        fBranchID = o.fBranchID,
                        BranchNameEn = o.BranchNameEn,
                        BranchNameAr = o.BranchNameAr,
                        DepartmentID = o.DepartmentID,
                        DepartmentNameEn = o.DepartmentNameEn,
                        DepartmentNameAr = o.DepartmentNameAr,
                        SectionID = o.SectionID,
                        SectionNameEn = o.SectionNameEn,
                        SectionNameAr = o.SectionNameAr,
                        fAddress = o.fAddress,
                        fTelephone = o.fTelephone,
                        fJob = o.fJob,
                        fGross = o.fGross,
                        fTax = o.fTax,
                        fDisc = o.fDisc,
                        fNet = o.fNet,
                        fDescription = o.fDescription,
                        fDeleted = o.fDeleted,
                        fShiftID = o.fShiftID,
                        fRepDate = o.fRepDate,
                        fReplicated = o.fReplicated,
                        fSrvcPro = o.fSrvcPro,
                        fTelephone2 = o.fTelephone2,
                        fTelephone3 = o.fTelephone3,
                        fPaymentType = o.fPaymentType,
                        fGender = o.fGender,
                        fAcountNo = o.fAcountNo,
                        fBank = o.fBank,
                        fBirth = o.fBirth,
                        fHiring = o.fHiring,
                        fIDNo = o.fIDNo,
                        fEmpType = o.fEmpType,
                        fPlayer = o.fPlayer,
                        fPathID = o.fPathID,
                        CanInsurance = o.CanInsurance,
                        CanTax = o.CanTax,
                        IqamaID = o.IqamaID,
                        IqamaDate1 = o.IqamaDate1,
                        IqamaDate2 = o.IqamaDate2,
                        PassportID = o.PassportID,
                        PassportDate1 = o.PassportDate1,
                        PassportDate2 = o.PassportDate2,
                        PassportIssue = o.PassportIssue,
                        NationalityID = o.NationalityID,
                        MartialStatusID = o.MartialStatusID,
                        NominationTypeID = o.NominationTypeID,
                        Qualification = o.Qualification,
                        Graduation = o.Graduation,
                        Experience = o.Experience,
                        IsuranceDate = o.IsuranceDate,
                        InsuranceSalary = o.InsuranceSalary,
                        ID_Issuer = o.ID_Issuer,
                        sIqamaDate1 = o.sIqamaDate1,
                        sIqamaDate2 = o.sIqamaDate2,
                        InsuranceNo = o.InsuranceNo,
                        WorkPrftNo = o.WorkPrftNo,
                        Commition = o.Commition,
                        CommitionVal = o.CommitionVal,
                        DirectManager = o.DirectManager,
                        WeekendID = o.WeekendID,
                        SubEmpID = o.SubEmpID,
                        AllowTime = o.AllowTime,
                        InsuranceOffice = o.InsuranceOffice,
                        ContractEnd = o.ContractEnd,
                        LifeInsurance = o.LifeInsurance,
                        SalayType = o.SalayType,
                        BasicInsuranceEmpVal = o.BasicInsuranceEmpVal,
                        ChangeInsuranceEmpVal = o.ChangeInsuranceEmpVal,
                        MachineID = o.MachineID,
                        InsuranceShareVal = o.InsuranceShareVal,
                        JobID = o.JobID,
                        BoundID = o.BoundID,
                        MilitryDate = o.MilitryDate,
                        SpecialNeeds = o.SpecialNeeds,
                        BloodType = o.BloodType,
                        PreventInsReason = o.PreventInsReason,
                        fStatus = o.fStatus,
                        fEmail = o.fEmail,
                        fCustomerService = o.fCustomerService,
                        MedicalInsType = o.MedicalInsType,
                        MedicalInsCompanion = o.MedicalInsCompanion,
                        UniFormSize = o.UniFormSize,
                        UniformColor = o.UniformColor,
                        UniformType = o.UniformType,
                        ReligionID = o.ReligionID,
                        fAddress2 = o.fAddress2,
                        JobType = o.JobType,
                        ChildCount = o.ChildCount,
                        CardNO = o.CardNO,
                        fJobEn = o.fJobEn,
                        IDRelease = o.IDRelease,
                        IDEnd = o.IDEnd,
                        TestPeriod = o.TestPeriod,
                        HiringRenew = o.HiringRenew,
                        WorkHour = o.WorkHour,
                        HourCost = o.HourCost,
                        AttendanceSetting = o.AttendanceSetting,
                        MedicalExpireDate = o.MedicalExpireDate,
                        CityOfficeFileNo = o.CityOfficeFileNo,
                        OfficeFileNo = o.OfficeFileNo,
                        ContractPeriod = o.ContractPeriod,
                        VacationPeriod = o.VacationPeriod,
                        SocialStatusID = o.SocialStatusID,
                    });

                return Shared.Helpers.PaginationHelper.Create(EmployeesList.AsQueryable(), pageId, take);

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<PaginationObject<SP_GetTblStoresDto>> GetAllStores(int pageId, int take)
        {
            try
            {
                //string StoredNamecount = "SP_GetTblStores_Count";
                //var Count = _context.Set<IntReturnDto>()
                //    .FromSqlRaw(StoredNamecount)
                //    .AsEnumerable()
                //    .First().Value;
                object[] parameters = { take, pageId - 1 };

                var StoredName = "SP_GetTblStores {0},{1}";
                var storeList = _context.Set<SP_GetTblStoresDto>().FromSqlRaw<SP_GetTblStoresDto>(StoredName, parameters).AsEnumerable()
                    .Select(o => new SP_GetTblStoresDto()
                    {
                        fID = o.fID,
                        fBranchID = o.fBranchID,
                        fName = o.fName,
                        fNameA = o.fNameA,
                        fDescription = o.fDescription,
                        fHallView = o.fHallView,
                        fDeleted = o.fDeleted,
                        fRepDate = o.fRepDate,
                        fReplicated = o.fReplicated,
                        fBranchCode = o.fBranchCode,
                        fPosted = o.fPosted,
                        fTransed = o.fTransed,
                        AccID = o.AccID,
                        UserCode = o.UserCode,
                        CostingType = o.CostingType,
                        StoreTypeID = o.StoreTypeID,
                        BrancheName = o.BrancheName,
                        BrancheNameA = o.BrancheNameA,
                    }).ToList();
                return Shared.Helpers.PaginationHelper.Create(storeList.AsQueryable(), pageId, take);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<int> getmaxcustId(int StoreId)
        {
            var maxID = _context.Set<Sp_fSubStoreCodeDto>().FromSqlRaw("Select ISNULL(Max(fSubStoreCode),0) + 1 As fSubStoreCode FROM tblSubStores WHERE LEFT(fSubStoreCode, " + 1 + ") = " + StoreId);

            var result = maxID.First().fSubStoreCode;
            return result;
        }

        public async Task<PaginationObject<SP_GetTblSuppliersDto>> GetAllSuppliers(int pageId, int take)
        {
            try
            {
                //string StoredNamecount = "SP_GettblSuppliers_Count";
                //var Count = _context.Set<IntReturnDto>()
                //    .FromSqlRaw(StoredNamecount)
                //    .AsEnumerable()
                //    .First().Value;
                object[] parameters = { take, pageId - 1 };

                var StoredName = "SP_GettblSuppliers {0},{1}";
                var supplierList = _context.Set<SP_GetTblSuppliersDto>().FromSqlRaw<SP_GetTblSuppliersDto>(StoredName, parameters).AsEnumerable()
                    .Select(o => new SP_GetTblSuppliersDto()
                    {
                        fID = o.fID,
                        fName = o.fName,
                        fNameA = o.fNameA,
                        UserCode = o.UserCode,
                        VatNo = o.VatNo,
                        fMobile = o.fMobile,
                        fEMail = o.fEMail,
                        fAddress = o.fAddress,
                        fDescription = o.fDescription,
                        Active = o.Active,
                        fDeleted = o.fDeleted,
                        fRepDate = o.fRepDate,
                        FuelCreditLimit = o.FuelCreditLimit,
                        fTelephone = o.fTelephone,
                        fCity = o.fCity,
                        fZipCode = o.fZipCode,
                        fFrieghtType = o.fFrieghtType,
                        fFrieghtCo = o.fFrieghtCo,
                        fPaymentPeriod = o.fPaymentPeriod,
                        fPaymentType = o.fPaymentType,
                        fStartBalance = o.fStartBalance,
                        fBranchID = o.fBranchID,
                        fReplicated = o.fReplicated,
                        fInvTransed = o.fInvTransed,
                        OpnBlncCurr = o.OpnBlncCurr,
                        SuppTypeID = o.SuppTypeID,
                        SuppClassID = o.SuppClassID,
                        SuppGroupID = o.SuppGroupID,
                        SuppActivityID = o.SuppActivityID,
                        MaxCrdtTime = o.MaxCrdtTime,
                        CountryID = o.CountryID,
                        CityID = o.CityID,
                        CntNameA = o.CntNameA,
                        CntName = o.CntName,
                        cntJob = o.cntJob,
                        cntPhone = o.cntPhone,
                        cntExt = o.cntExt,
                        cntEmail = o.cntEmail,
                        UserName = o.UserName,
                        Password = o.Password,
                        fOpenBlanceType = o.fOpenBlanceType,
                        fPhone2 = o.fPhone2,
                        fPhone3 = o.fPhone3,
                        fFax = o.fFax,
                        fWebSite = o.fWebSite,
                        fAllowLimit = o.fAllowLimit,
                        EarnedDiscountAccount = o.EarnedDiscountAccount,
                        MaxLC = o.MaxLC,
                        MaxLG = o.MaxLG,
                        MainSupplierID = o.MainSupplierID,
                        PriceTypeID = o.PriceTypeID,
                        UIG_ID = o.UIG_ID,
                        AccountArabicName = o.AccountArabicName,
                        AccountEnglishName = o.AccountEnglishName,
                    });
                return Shared.Helpers.PaginationHelper.Create(supplierList.AsQueryable(), pageId, take);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<SP_UserSettingsDto> GetBranchStoreSettingByBranchID(int BranchID)
        {
            try
            {
                string StoredNamecount = "[dbo].[SP_UserSettings] {0}";
                object[] parameters = { BranchID };
                var userSettings = _context.Set<SP_UserSettingsDto>()
                    .FromSqlRaw(StoredNamecount, parameters)
                    .AsEnumerable();

                return userSettings.ToList().First();
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
