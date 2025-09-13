using AlnaseejErp.Core.Services.OfferManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.OfferMangment;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AlnaseejErp.API.Controllers.OfferManagment
{
    [Route("api/OfferManagment/[controller]")]
    [ApiController]
    [Authorize]

    public class GroupOfferController : AlnaseejErpController
    {
        private readonly IGroupOfferServices _GroupOfferServices;
        public GroupOfferController(IGroupOfferServices GroupOfferServices)
        {
            _GroupOfferServices = GroupOfferServices;
        }
        [HttpGet("GetAllGroupOffer")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<GroupOfferDto>>), 200)]
        public async Task<IActionResult> GetAllGroupOffer(int pageNum = 1, int pageSize = 10)
        {
            var result = await _GroupOfferServices.GetAllGroupOffer(pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetGroupOfferById")]
        [ProducesResponseType(typeof(GenericResponse<GroupOfferForCreatUpdateDto>), 200)]
        public async Task<IActionResult> GetGroupOfferById(int Id)
        {
            var result = await _GroupOfferServices.GetGroupOfferById(Id);
            return Success(result);
        }


        [HttpPost("CreateGroupOffer")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateGroupOffer([FromBody] GroupOfferForCreatUpdateDto groupOfferForCreatUpdateDto)
        {
            var result = await _GroupOfferServices.CreateGroupOffer(groupOfferForCreatUpdateDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);

            return Success(result);
        }

        [HttpPost("UpdateGroupOffer")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateGroupOffer([FromBody] GroupOfferForCreatUpdateDto groupOfferForCreatUpdateDto)
        {
            var result = await _GroupOfferServices.UpdateGroupOffer(groupOfferForCreatUpdateDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);

            return Success(result);

        }

        [HttpGet("DeleteGroupOffer")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteGroupOffer(int Id)
        {
            var result = await _GroupOfferServices.DeleteGroupOffer(Id);
            return Success(result);
        }





    }
}
