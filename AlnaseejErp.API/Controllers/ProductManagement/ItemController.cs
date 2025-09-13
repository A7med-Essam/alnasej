using AlnaseejErp.Core.Services.ProductManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.ProductManagement;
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

namespace AlnaseejErp.API.Controllers.ProductManagement
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]

    public class ItemController : AlnaseejErpController
    {
        private readonly IItemServices _itemServiceses;

        public ItemController(IItemServices itemServices)
        {
            _itemServiceses  = itemServices;
        }

        [HttpGet("GetAllItems")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<TblItemDto>>), 200)]
        public async Task<IActionResult> GetAllItems(int pageNum = 1, int pageSize = 10)
        {
            var result = await _itemServiceses.GetAllItems(pageNum, pageSize);
            return Success(result);
        }
        
        [HttpPost("GetAllItemsFilterd")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<TblItemDto>>), 200)]
        public async Task<IActionResult> GetAllItemsFilterd([FromBody] ItemSearchDto itemSearchDto  ,int pageNum = 1, int pageSize = 10)
        {
            var result = await _itemServiceses.GetAllItemsFilterd(itemSearchDto,pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetItemsByGroupID")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<TblItemDto>>), 200)]
        public async Task<IActionResult> GetItemsByGroupID(long GroupID, int pageNum = 1, int pageSize = 10)
        {
            var result = await _itemServiceses.GetItemsByGroupID(GroupID, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetItemById")]
        [ProducesResponseType(typeof(GenericResponse<TblItemDto>), 200)]
        public async Task<IActionResult> GetItemById(int ItmeID)
        {
            var result = await _itemServiceses.GetItemById(ItmeID);
            return Success(result);
        }

        [HttpPost("CreateItem")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateItem([FromBody] TblItemDto ItemDto)
        {
            var result = await _itemServiceses.CreateItem(ItemDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpPost("UpdateItem")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateItem([FromBody] TblItemDto ItemDto)
        {
            var result = await _itemServiceses.UpdateItem(ItemDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpGet("DeleteItem")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteItem(int ItemID)
        {
            var result = await _itemServiceses.DeleteItem(ItemID);
            if (!result)
                return Error((int)ErrorMessages.Error_Deleting_Data, (int)HttpStatusCode.BadRequest);
            return Success();
        }


        [HttpGet("Search")]
        [ProducesResponseType(typeof(GenericResponse<IEnumerable<CommonSimpleDTO>>), 200)]
        public IActionResult Search(string txt)
        {
            var result =  _itemServiceses.Search(txt);
            return Success(result);
        }
    }
}
