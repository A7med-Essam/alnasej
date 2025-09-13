using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.DTOs.Administration;
using System.Collections.Generic;
using AlnaseejErp.Domain.DTOs;
using Microsoft.VisualBasic;
using System;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AlnaseejErp.API.Controllers.Administration
{
    [Route("api/Adminstration/[controller]")]
    [ApiController]
    [Authorize]
    public class UserBranchesController : AlnaseejErpController
    {
        #region properities
        private readonly IUserBranchesServices _userBranchesServices;
        #endregion properities
        #region CTORS
        public UserBranchesController(IUserBranchesServices userBranchesServices)
        {
            _userBranchesServices = userBranchesServices;
        }
        #endregion CTORS

        [HttpGet("GetBranche")]
        [ProducesResponseType(typeof(GenericResponse<List<Sp_UserBranchesDto>>), 200)]
        public async Task<IActionResult> GetBranche()
        {
            var result = await _userBranchesServices.Getbranche();
            return Success(result);
        }
        [HttpGet("GetUserBranchesByUserId")]
        [ProducesResponseType(typeof(GenericResponse<List<Sp_UserBranchesDto>>), 200)]
        public async Task<IActionResult> GetUserBranchesByUserId(int userId)
        {
            var result = await _userBranchesServices.GetUserBranchesById(userId);
            return Success(result);
        }
        
        [HttpGet("Get_Binded_Branches_For_CurrUser")]
        [ProducesResponseType(typeof(GenericResponse<List<Sp_UserBranchesDto>>), 200)]
        public async Task<IActionResult> Get_Binded_Branches_For_CurrUser()
        {
            //say the current user id is 1
            var result = await _userBranchesServices.Get_Binded_Branches_By_UserId(1);
            return Success(result);
        }
        [HttpPost("Save")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Save([FromBody] List<UserBrancheDto> UserBranches)
        {
            var result = await _userBranchesServices.Save(UserBranches);
            if(result)
            return Success(result);
            else
             return Error((int)ErrorMessages.Error_Saving, 400);
        }
        [HttpPost("ChangeBranche")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> ChangeBranche(int BrnacheID)
        {
            int UserID=1;
            //say the current user id is 1
            var result = await _userBranchesServices.Changebranche(BrnacheID,UserID);
            if (result>0)
                return Success(result);
            else
                return Error((int)ErrorMessages.Error_Saving, 400);
        }
    }
}
