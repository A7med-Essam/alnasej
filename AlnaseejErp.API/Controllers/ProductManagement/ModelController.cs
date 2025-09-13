using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.ProductManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.RequestAndResponse;
using System.Net;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Domain.DTOs.ProductManagement.Model;
using AlnaseejErp.Shared.Helpers;

namespace AlnaseejErp.API.Controllers.ProductManagement
{
    [Route("api/ProductManagement/[controller]")]
    [ApiController]
    [Authorize]
    public class ModelController : AlnaseejErpController
    {
        private readonly IModelServices _modelServices;
        public ModelController(IModelServices modelServices)
        {
            _modelServices = modelServices;
        }

        [HttpGet("GetAllModel")]
        [ProducesResponseType(typeof(GenericResponse<List<SP_ManItemForProductionHdrDto>>), 200)]
        public async Task<IActionResult> GetAllModel()
        {
            var result = await _modelServices.GetAllModel();
            return Success(result);
        }
        
        [HttpGet("GetModelDetailComponents")]
        [ProducesResponseType(typeof(GenericResponse<List<ProductionManItemDtlComponentDto>>), 200)]
        public IActionResult GetModelDetailComponents(int modelID)
        {
            var result = _modelServices.GetModelDetailComponents(modelID);
            return Success(result);
        }

        [HttpGet("UpdateActive")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateActive(bool active, int hfHdrId)
        {
            var result = await _modelServices.UpdateActive(active, hfHdrId);
            return Success(result);
        }
        
        [HttpGet("UpdateChkSaudi")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateChkSaudi(bool active, int hfHdrId)
        {
            var result = await _modelServices.UpdateChkSaudi(active, hfHdrId);
            return Success(result);
        }
        
        [HttpPost("UpdateModelDetails")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateModelDetails([FromBody] ProductionManItemDetailDto updateModelDetailDto)
        {          
            try
            {
                if (!ModelState.IsValid)
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Invalid_Data);

                var result = await _modelServices.UpdateModelDetails(updateModelDetailDto);
                return Success(result);
            }
            catch (Exception ex)
            {
                if (ex is ApplicationException)
                    throw;
                else
                    return Error(Int32.Parse(ex.Message), StatusCodes.Status400BadRequest);
            }
        }

        [HttpGet("GetModelDetails")]
        [ProducesResponseType(typeof(GenericResponse<ProductionManItemDetailDto>), 200)]
        public IActionResult GetModelDetails(int modelID)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Invalid_Data);

                var result = _modelServices.GetModelDetails(modelID);
                return Success(result);
            }
            catch (Exception ex)
            {
                if (ex is ApplicationException)
                    throw;
                else
                    return Error((int)ErrorMessages.Failed, (int)HttpStatusCode.BadRequest);
            }
        }

        [HttpGet("CheckMain")]
        [ProducesResponseType(typeof(GenericResponse<List<SP_ManItemForProductionHdrDto>>), 200)]
        public async Task<IActionResult> CheckMain(int hfHdrId)
        {
            var result = await _modelServices.CheckMain(hfHdrId);
            return Success(result);
        }

        [HttpPost("SaveAddManItem")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> AddManItem([FromBody] ManItemForProductionDtlDto ManItemForProductionDtlDto)
        {
            var result = await _modelServices.AddManItem(ManItemForProductionDtlDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);

            return Success(result);
        }
        
        [HttpGet("DeleteManItem")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteManItem(int Id)
        {
            var result = await _modelServices.deleteManItem(Id);
            return Success(result);
        }

        [HttpGet("GetModelCost")]
        [ProducesResponseType(typeof(GenericResponse<List<ManItemForProductionCostDto>>), 200)]
        public async Task<IActionResult> GetAllProductionCost(int modelId)
        {
            var result = await _modelServices.GetAllProductionCost(modelId);
            return Success(result);
        }

        [HttpPost("UpdateModelCost")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateModelCost([FromBody] List<ManItemForProductionCostDto> manItemForProductionCostDtos)
        {
            var result = await _modelServices.UpdateModelCost(manItemForProductionCostDtos);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);

            return Success(result);
        }

        [HttpPost("AddProductionCost")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> AddProductionCost([FromBody] ManItemForProductionCostDto ManItemCostForCreatDto)
        {
            var result = await _modelServices.AddProductionCost(ManItemCostForCreatDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);

            return Success(result);
        }
        
        [HttpGet("DeleteProductionCost")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteProductionCost(int Id)
        {
            var result = await _modelServices.DeleteProductionCost(Id);
            return Success(result);
        }

        [HttpPost("UpdateProductionLine")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateProductionLine([FromBody] ManItemForProductionHdrupdateDto ManItemForProductionHdrupdateDto)
        {
            var result = await _modelServices.UpdateProductionLine(ManItemForProductionHdrupdateDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);

            return Success(result);
        }
    }
}