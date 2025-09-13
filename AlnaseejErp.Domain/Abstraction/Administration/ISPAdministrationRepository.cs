using System.Collections.Generic;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.Administration;
using AlnaseejErp.Domain.DTOs.Administration.TblPagesFields;
using AlnaseejErp.Domain.DTOs.Administration.UserCashFields;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.Users;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Domain.Abstraction.Administration
{
    public interface ISPAdministrationRepository
    {
        Task<PaginationObject<Sp_UserStoresDto>> GetUserStoresByUserId(int id , int pageNum, int pageSize);
        #region Hussein
        Task<bool> EmbroideryPriceSittingInsert(EmbroideryPriceSettingsDto objEmbroideryPriceSettingsDto);
        Task<bool> EmbroideryPriceSittingUpdate(EmbroideryPriceSettingsDto objEmbroideryPriceSettingsDto);
        Task<bool> EmbroideryPriceSittingDelete(int id);
        Task<bool> EmbroideryPriceSittingDeleteAll();
        Task<EmbroideryPriceSettingsDto> EmbroideryPriceSittingSelectByPK(int Id);
        Task<PaginationObject<EmbroideryPriceSettingsDto>> EmbroideryPriceSittingSelectMultipleByPK(string ID, int pageNum, int pagSize);
        Task<List<IntReturnDto>> GetPermissionIdsByGroupId(int id);
        #endregion
        Task<PaginationObject<Sp_Tblpagesfield_SelectDto>> GetTblPagesField(TblPagesFieldsDto pagesFieldsDto, int pageId, int take);
        PaginationObject<Sp_UserPrivilegeDto> GetUserPrivilegesByUserId(int UserID, int pageId, int take);
        IEnumerable<Sp_UserCashDto> GetUserCashByUserId(int UserID);
        Sp_UserPrivilegePageDto GetUserPrivilegesByUserIdAndPageID(int userID, int pageId);
        PaginationObject<Sp_UserDto> GetUsers(Sp_UsersSelectParamsDto searchParams, int pageNum, int PageSize);
    }
}