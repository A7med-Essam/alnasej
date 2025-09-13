//using Microsoft.AspNetCore.Mvc;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using System.Net;
//using AlnaseejErp.Core.Services.Administration.Abstraction;
//using AlnaseejErp.Domain.DTOs.Administration.UserGroups;
//using AlnaseejErp.Shared.BaseController;
//using AlnaseejErp.Shared.DTOs;
//using AlnaseejErp.Shared.RequestAndResponse;
//using AlnaseejErp.Domain.DTOs.Administration.UserBranches;
//// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

//namespace AlnaseejErp.API.Controllers.MainSystem
//{
//    [Route("api/MainSystem/[controller]")]
//    [ApiController]
//    public class BranchesController : AlnaseejErpController
//    {
//        private readonly IUserBranchesServices _userBranchesServices;
//        public BranchesController(IUserBranchesServices userBranchesServices)
//        {
//            _userBranchesServices = userBranchesServices;
//        }
       
//        [HttpGet("GetAll")]
//        [ProducesResponseType(typeof(GenericResponse<PaginationObject<UsersBranchDto>>), 200)]
//        public async Task<IActionResult> GetAll()
//        {
//            var result = await _userBranchesServices.GetAll();
//            return Success(result);
//        }


//    }
//}
