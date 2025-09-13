using AlnaseejErp.Core.Services.ProductManagement.Abstraction;
using AlnaseejErp.Core.Services.ProductManagement.Implementation;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace AlnaseejErp.API.Controllers.ProductManagement
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class ItemTypeController : AlnaseejErpController
    {
        private readonly IItemTypeServices _itemTypeServices;
        public ItemTypeController(IItemTypeServices itemTypeServices)
        {
            _itemTypeServices = itemTypeServices;
        }
        [HttpGet("GetAllItemsType")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<TblItemsTypeDto>>), 200)]
        public async Task<IActionResult> GetAllItemsType(int pageNum =1, int pageSize=10)
        {
            var result = await _itemTypeServices.GetAllItemsType( pageNum,  pageSize);
            return Success(result);
        }

    }
}
