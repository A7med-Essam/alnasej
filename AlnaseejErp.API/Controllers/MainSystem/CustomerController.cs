using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.RequestAndResponse;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Domain.DTOs.MainSystem.Customers;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;

namespace AlnaseejErp.API.Controllers.MainSystem
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]

    public class CustomerController : AlnaseejErpController
    {
        private readonly ICustomerServices _customerServices;

        public CustomerController( ICustomerServices customerServices)
        {
            _customerServices = customerServices;
        }

        [HttpPost("Create")]
        [ProducesResponseType(typeof(GenericResponse<CustomerDto>), 200)]
        public async Task<IActionResult> Create([FromBody] CustomerDto customerDto)
        {
            var result = await _customerServices.Create(customerDto);
            if (result==null)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpPost("Update")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Update([FromBody] CustomerDto customerDto)
        {
            var result = await _customerServices.Update(customerDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpGet("GetById")]
        [ProducesResponseType(typeof(GenericResponse<CustomerDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _customerServices.GetById(id);
            return Success(result);
        }

        [HttpGet("GetAll")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<CustomerDto>>), 200)]
        public async Task<IActionResult> GetAll(int pageNum = 1, int pageSize = 10)
        {
            var result = await _customerServices.GetAll(pageNum, pageSize);
            return Success(result);
        }
        [HttpPost("GetAllFilterd")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<CustomerDto>>), 200)]
        public async Task<IActionResult> GetAllFilterd([FromBody] CustomerSearchDto customerSearchDto ,int pageNum = 1, int pageSize = 10)
        {
            var result = await _customerServices.GetAllFilterd(customerSearchDto,pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("SearchCustomer")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SimpleCustomerSeachReturnDto>>), 200)]
        public async Task<IActionResult> SearchCustomer([FromQuery] SimpleCustomerSearchDto customerSearchDto, int pageNum = 1, int pageSize = 10)
        {
            var result = await _customerServices.SearchCustomer(customerSearchDto, pageNum, pageSize);
            return Success(result);
        }
        [HttpDelete("Delete")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<bool>>), 200)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _customerServices.Delete(id);
            return Success(result);
        }


    }
}
