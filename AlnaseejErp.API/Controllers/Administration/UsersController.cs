using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.DTOs.Administration.Users;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.Users;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;

namespace AlnaseejErp.API.Controllers.Administration
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class UsersController : AlnaseejErpController
    {

        private readonly IUsersService _usersServices;

        public UsersController(IUsersService usersServices)
        {
            _usersServices = usersServices;
        }

        [HttpPost("GetAllUsers")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_UserDto>>), 200)]
        public IActionResult GetAllUsers(Sp_UsersSelectParamsDto searchParams, int pageNum = 1, int pageSize = 10)
        {
            var result = _usersServices.GetAllUsers(searchParams, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetById")]
        [ProducesResponseType(typeof(GenericResponse<Sp_UsersDto>), 200)]
        public async Task<IActionResult> GetById(int UserID)
        {
            var result = await _usersServices.GetById(UserID);
            return Success(result);
        }

        [HttpPost("Create")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Create([FromBody] TblUserDto userDto)
        {
            var result = await _usersServices.CreateUser(userDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpPost("Update")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Update([FromBody] TblUserDto userDto)
        {
            var result = await _usersServices.UpdateUser(userDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success();
        }
        [HttpPost("ChangePassword")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePaswordDto changepasswordDto)
        {
            try
            {
                var result = await _usersServices.ChangePassword(changepasswordDto, GetUserData());
                return Success("", (int)SuccessMessages.Msg_Success);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                // TO DO : Log Error 
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_Updating);

            }
        }

        [HttpPost("GetUserInfo")]
        [ProducesResponseType(typeof(GenericResponse<LoggedUserInfoDTO>), 200)]
        public async Task<IActionResult> GetUserInfo()
        {
            try
            {
                var loggedUserid = GetUserData().Userid;
                var result = await _usersServices.GetUserInfo(loggedUserid);

                return Success(result, (int)SuccessMessages.Msg_Success);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                // TO DO : Log Error 
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_Updating);

            }
        }

        [HttpGet("Delete")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Delete(int UserID)
        {
            var result = await _usersServices.DeleteUser(UserID);
            if (!result)
                return Error((int)ErrorMessages.Error_Deleting_Data, (int)HttpStatusCode.BadRequest);
            return Success();
        }
        [HttpGet("ChangeLanguage")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> ChangeLanguage(string  language)
        {
            try
            {
                var userID = GetUserData().Userid;
                Language languageEnum = (Language)Enum.Parse(typeof(Language), language);  
                var result = await _usersServices.ChangeLanguage(userID, languageEnum );
                return Success(result);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                // TO DO : Log Error 
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_Updating);

            }

        }

    }
}
