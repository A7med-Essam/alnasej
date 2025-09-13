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

    public class ItemsOfferController : AlnaseejErpController
    {
        private readonly IItemsOfferServices _ItemsOfferServices;
        public ItemsOfferController(IItemsOfferServices ItemsOfferServices)
        {
            _ItemsOfferServices = ItemsOfferServices;
        }
        [HttpGet("GetAllItemsOffer")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<ItemsOfferDto>>), 200)]
        public async Task<IActionResult> GetAllItemsOffer(int pageNum = 1, int pageSize = 10)
        {
            var result = await _ItemsOfferServices.GetAllItemsOffer(pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetItemsOfferById")]
        [ProducesResponseType(typeof(GenericResponse<ItemsOfferCreatUpdateDto>), 200)]
        public async Task<IActionResult> GetItemsOfferById(int Id)
        {
            var result = await _ItemsOfferServices.GetItemsOfferById(Id);
            return Success(result);
        }


        [HttpPost("CreateItemsOffer")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateItemsOffer([FromBody] ItemsOfferCreatUpdateDto itemsOfferCreatUpdateDto)
        {
            var result = await _ItemsOfferServices.CreateItemsOffer(itemsOfferCreatUpdateDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);

            return Success(result);
        }

        [HttpPost("UpdateItemsOffer")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateItemsOffer([FromBody] ItemsOfferCreatUpdateDto itemsOfferCreatUpdateDto)
        {
            var result = await _ItemsOfferServices.UpdateItemsOffer(itemsOfferCreatUpdateDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);

            return Success(result);

        }

        [HttpGet("DeleteItemsOffer")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteItemsOffer(int Id)
        {
            var result = await _ItemsOfferServices.DeleteItemsOffer(Id);
            return Success(result);
        }





    }
}
