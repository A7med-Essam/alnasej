using AlnaseejErp.Domain.DTOs.Administration.Users;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.Users;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.Administration.Abstraction
{
    public interface IUsersService
    {
        PaginationObject<Sp_UserDto> GetAllUsers(Sp_UsersSelectParamsDto searchParams, int pageNum, int PageSize);
        Task<TblUserDto> GetById(int UserID);
        Task<bool> CreateUser(TblUserDto UserDto);
        Task<bool> UpdateUser(TblUserDto UserDto);
        Task<bool> DeleteUser(int UserID);
        Task<bool> ChangePassword(ChangePaswordDto changePasswordDto,UserInfoDTO userInfoDTO);
         string EncryptPassword(string UserName, string Password);
        Task<LoggedUserInfoDTO> GetUserInfo(int loggedUserid);
        Task<bool> ChangeLanguage(int userID, Shared.Enum.Language language);
    }
}
