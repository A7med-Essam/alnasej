using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.Administration;
using AlnaseejErp.Domain.DTOs.Administration.TblPagesFields;
using AlnaseejErp.Domain.DTOs.Administration.UserCashFields;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.Users;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.Administration
{
    public class SPAdministrationRepository : ISPAdministrationRepository
    {

        private readonly ERP_TestContext _context;

        public SPAdministrationRepository(ERP_TestContext context)
        {
            _context = context;
        }

        public async Task<List<IntReturnDto>> GetPermissionIdsByGroupId(int id)
        {
            object[] parameter = { id };
            string StoredNamecount = "Sp_GetPermissionIdsByGroupId  {0}";
            var permissions = _context.Set<IntReturnDto>()
                .FromSqlRaw(StoredNamecount, parameter).ToList();

            return await Task.FromResult(permissions);
        }

        public async Task<PaginationObject<Sp_Tblpagesfield_SelectDto>> GetTblPagesField(
            TblPagesFieldsDto pagesFieldsDto, int pageId, int take)
        {
            try
            {
                object[] parametersCount =
                {
                    pagesFieldsDto.Id == 0 ? null : pagesFieldsDto.Id,
                    pagesFieldsDto.Headid == 0 ? null : pagesFieldsDto.Headid,
                    pagesFieldsDto.TextName == "" ? null : pagesFieldsDto.TextName,
                    pagesFieldsDto.TextNameAr == "" ? null : pagesFieldsDto.TextNameAr,
                    pagesFieldsDto.TextNameCode == "" ? null : pagesFieldsDto.TextNameCode,
                    pagesFieldsDto.TypeObject == "" ? null : pagesFieldsDto.TypeObject,
                    pagesFieldsDto.Status == 0 ? null : pagesFieldsDto.Status,
                    pagesFieldsDto.RadLabelNameCode == "" ? null : pagesFieldsDto.RadLabelNameCode

                };


                string StoredNamecount = "SP_TBLPAGESFIELD_Count  {0},{1},{2},{3},{4},{5},{6},{7}";
                var Count = _context.Set<IntReturnDto>()
                    .FromSqlRaw(StoredNamecount, parametersCount)
                    .AsEnumerable()
                    .First().Value;
                object[] parameters =
                {
                    pagesFieldsDto.Id == 0 ? null : pagesFieldsDto.Id,
                    pagesFieldsDto.Headid == 0 ? null : pagesFieldsDto.Headid,
                    pagesFieldsDto.TextName == "" ? null : pagesFieldsDto.TextName,
                    pagesFieldsDto.TextNameAr == "" ? null : pagesFieldsDto.TextNameAr,
                    pagesFieldsDto.TextNameCode == "" ? null : pagesFieldsDto.TextNameCode,
                    pagesFieldsDto.TypeObject == "" ? null : pagesFieldsDto.TypeObject,
                    pagesFieldsDto.Status == 0 ? null : pagesFieldsDto.Status,
                    pagesFieldsDto.RadLabelNameCode == "" ? null : pagesFieldsDto.RadLabelNameCode, take, pageId

                };

                var StoredName = "SP_TBLPAGESFIELD_Select {0},{1},{2},{3},{4},{5},{6},{7},{8},{9}";
                var PagesFieldsList = _context.PagesFieldsDtos
                    .FromSqlRaw<Sp_Tblpagesfield_SelectDto>(StoredName, parameters).AsEnumerable()
                    .Select(o => new Sp_Tblpagesfield_SelectDto()
                    {
                        id = o.id,
                        Headid = o.Headid,
                        Status = o.Status,
                        radLabelNameCode = o.radLabelNameCode,
                        textName = o.textName,
                        textNamea = o.textNamea,
                        textNameCode = o.textNameCode,
                        typeObject = o.typeObject,

                    });
                return Shared.Helpers.PaginationHelper.Create(PagesFieldsList.AsQueryable(), pageId, take);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<PaginationObject<Sp_UserStoresDto>> GetUserStoresByUserId(int id, int pageNum, int pageSize)
        {
            try
            {
                object[] parameters = { id };
                var StoredName = "SP_UserStores_GetByUserID {0}";
                var userStoresList = _context.StoresDtos.FromSqlRaw<Sp_UserStoresDto>(StoredName, parameters)
                    .AsEnumerable()
                    .Select(o => new Sp_UserStoresDto()
                    {
                        UserId = o.UserId,
                        Bind = o.Bind,
                        StoreId = o.StoreId,
                        StoreName = o.StoreName,
                    });
                return Shared.Helpers.PaginationHelper.Create(userStoresList.AsQueryable(), pageNum, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        #region REHAM

        public PaginationObject<Sp_UserPrivilegeDto> GetUserPrivilegesByUserId(int userID, int pageId, int take)
        {
            try
            {
                UpdateUserPrivilegesAfterAddGroupPermissios(userID);
                object[] countParameters = { userID };

                string StoredNamecount = "SP_UserPrivilegesCount_SelectByUserID {0}";
                var Count = _context.Set<IntReturnDto>()
                    .FromSqlRaw(StoredNamecount, countParameters)
                    .AsEnumerable()
                    .First().Value;
                object[] parameters = { userID, take, pageId - 1 };

                string StoredName = "[dbo].[SP_UserPrivileges_SelectByUserID] {0},{1},{2}";
                var userPrivilegeList = _context.UserPrivilegeDtos
                    .FromSqlRaw<Sp_UserPrivilegeDto>(StoredName, parameters).AsEnumerable()
                    .Select(u => new Sp_UserPrivilegeDto()
                    {
                        ID = u.ID,
                        UserID = u.UserID,
                        PageID = u.PageID,
                        EnglishName = u.EnglishName,
                        ArabicName = u.ArabicName,
                        NewFunction = u.NewFunction,
                        EditFunction = u.EditFunction,
                        SaveFunction = u.SaveFunction,
                        PostFunction = u.PostFunction,
                        DeleteFunction = u.DeleteFunction,
                        CancelFunction = u.CancelFunction,
                        SearchFunction = u.SearchFunction,
                        PrintFunction = u.PrintFunction,
                        RejectFunction = u.RejectFunction
                    });
                return Shared.Helpers.PaginationHelper.Create(userPrivilegeList.AsQueryable(), pageId, take);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public Sp_UserPrivilegePageDto GetUserPrivilegesByUserIdAndPageID(int userID, int pageId)
        {
            try
            {
                object[] parameters = { userID, pageId };

                string StoredName = "[dbo].[SP_UserPrivileges_SelectBYUserIDAndPageID] {0},{1}";
                var userPrivilegeList = _context.UserPrivilegePageDtos
                    .FromSqlRaw<Sp_UserPrivilegePageDto>(StoredName, parameters).AsEnumerable()
                    .Select(u => new Sp_UserPrivilegePageDto()
                    {
                        ID = u.ID,
                        UserID = u.UserID,
                        PageID = u.PageID,
                        NewFunction = u.NewFunction,
                        EditFunction = u.EditFunction,
                        SaveFunction = u.SaveFunction,
                        PostFunction = u.PostFunction,
                        DeleteFunction = u.DeleteFunction,
                        CancelFunction = u.CancelFunction,
                        SearchFunction = u.SearchFunction,
                        PrintFunction = u.PrintFunction,
                        RejectFunction = u.RejectFunction
                    }).FirstOrDefault();
                return userPrivilegeList;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public IEnumerable<Sp_UserCashDto> GetUserCashByUserId(int UserID)
        {
            try
            {
                object[] parameters = { UserID };
                string StoredName = "[dbo].[SP_UserCash_GetByUserID] {0}";
                var userCashList = _context.UserCashDtos.FromSqlRaw<Sp_UserCashDto>(StoredName, parameters)
                    .AsEnumerable()
                    .Select(u => new Sp_UserCashDto()
                    {
                        fID = u.fID,
                        UserID = u.UserID,
                        CashID = u.CashID,
                        CashNameAr = u.CashNameAr,
                        CashNameEn = u.CashNameEn,
                        Bind = u.Bind
                    });

                return userCashList;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public PaginationObject<Sp_UserDto> GetUsers(Sp_UsersSelectParamsDto searchParams, int pageNum, int pageSize)
        {
            try
            {
                object[] parameters =
                {
                    pageSize, (pageNum-1)
                };
                string StoredNamecount = "SP_TBLUSERS_COUNT";
                var Count = _context.Set<IntReturnDto>()
                    .FromSqlRaw(StoredNamecount)
                    .AsEnumerable().FirstOrDefault().Value;
                var storedName = "[dbo].[SP_TBLUSERS] {0},{1}";
                var usersList = _context.Sp_UserDtos
                    .FromSqlRaw<Sp_UserDto>(storedName, parameters).AsEnumerable()
                    .Select(u => new Sp_UserDto()
                    {
                        USERID = u.USERID,
                        USERNAME = u.USERNAME,
                        EmployeeID = u.EmployeeID,
                        EmployeeNameAr = u.EmployeeNameAr,
                        EmployeeNameEn = u.EmployeeNameEn,
                        FullName = u.FullName,
                        GROUPID = u.GROUPID,
                        GroupNameAr = u.GroupNameAr,
                        GroupNameEn = u.GroupNameEn,
                        BranchID = u.BranchID,
                        BranchNameAr = u.BranchNameAr,
                        BranchNameEn = u.BranchNameEn,
                        KADIID = u.KADIID,
                        Lang = u.Lang,
                        LASTLOGINTIME = u.LASTLOGINTIME,
                        STATUSID = u.STATUSID,
                        UIG_ID = u.UIG_ID,
                        Play = u.Play,
                        USERDISCOUNT = u.USERDISCOUNT,
                        USERPREPAID = u.USERPREPAID
                    });


                return Shared.Helpers.PaginationHelper.Create(usersList.AsQueryable(), pageNum, pageSize);
                ;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #endregion

        #region Hussein

        public async Task<bool> EmbroideryPriceSittingInsert(EmbroideryPriceSettingsDto objEmbroideryPriceSettingsDto)
        {
            try
            {
                object[] parameters =
                {
                    objEmbroideryPriceSettingsDto.Qunatity,
                    objEmbroideryPriceSettingsDto.PricePercent
                };
                var StoredName = "SP_EmbroideryPriceSettings_Insert {0},{1}";
                var x = _context.Database.ExecuteSqlRaw(StoredName, parameters); //.FromSqlRaw(StoredName, parameters);
                return x > 0;
            }
            catch (Exception ex)
            {
                throw new NotImplementedException(ex.ToString());
            }

        }

        public async Task<bool> EmbroideryPriceSittingUpdate(EmbroideryPriceSettingsDto objEmbroideryPriceSettingsDto)
        {
            try
            {

                object[] parameters =
                {
                    objEmbroideryPriceSettingsDto.ID,
                    objEmbroideryPriceSettingsDto.Qunatity,
                    objEmbroideryPriceSettingsDto.PricePercent
                };
                string StoredName = "SP_EmbroideryPriceSettings_UpdateByPK {0},{1},{2}";
                var result = _context.Database.ExecuteSqlRaw(StoredName, parameters);
                return result > 0;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public async Task<bool> EmbroideryPriceSittingDelete(int id)
        {
            try
            {
                // This Stored procedure sets the quantity with 0 insteed of removing the row 
                object[] parameters = { id };
                var StoredName = "SP_EmbroideryPriceSettings_DeleteByPK {0}";
                var result = _context.Database.ExecuteSqlRaw(StoredName, parameters);

                return result > 0;
            }
            catch (Exception Ex)
            {

                return false;
            }



        }

        public async Task<bool> EmbroideryPriceSittingDeleteAll()
        {

            //SqlCommand Sqlcomm = new SqlCommand();
            //Sqlcomm.CommandType = CommandType.StoredProcedure;
            //Sqlcomm.CommandText = "SP_EmbroideryPriceSettings_DeleteAll";

            //int result = base.ExecuteNoneQuery(Sqlcomm);
            return false;
        }

        public async Task<EmbroideryPriceSettingsDto> EmbroideryPriceSittingSelectByPK(int Id)
        {
            try
            {
                object[] parameters = { Id };
                var StoredName = "SP_EmbroideryPriceSettings_SelectByPK {0}";
                var embroideryPriceSettingsDto = _context.EmbroideryPriceSettingsDto.FromSqlRaw(StoredName, parameters);
                return embroideryPriceSettingsDto.AsEnumerable().AsEnumerable().FirstOrDefault();
            }
            catch (Exception Ex)
            {

                return null;
            }


        }

        public async Task<PaginationObject<EmbroideryPriceSettingsDto>> EmbroideryPriceSittingSelectMultipleByPK(string ID, int pageNum, int pagSize)
        {
            try
            {
                object[] parameters = { ID };
                var StoredName = "SP_EmbroideryPriceSettings_SelectMultipleByPK";
                var embroideryPriceSettingsDtos = _context.EmbroideryPriceSettingsDto.FromSqlRaw(StoredName, parameters);
                return Shared.Helpers.PaginationHelper.Create(embroideryPriceSettingsDtos, pageNum, pagSize);

            }
            catch (Exception)
            {


                return null;
            }

        }

        private bool UpdateUserPrivilegesAfterAddGroupPermissios(int userId)
        {
            object[] parameter = { userId };
            string StoredNamecount = "SP_UpdateUserPrivilegesAfterAddGroupPermissios  {0}";
            return  _context.Database.ExecuteSqlRaw(StoredNamecount, parameter) > 0;
        }

        #endregion
    }
}



