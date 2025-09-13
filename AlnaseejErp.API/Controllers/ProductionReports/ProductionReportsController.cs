using AlnaseejErp.Core.Services.ProductionManagment.Abstraction;
using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using AlnaseejErp.Domain.DTOs.SP;
using System.Threading.Tasks;

namespace AlnaseejErp.API.Controllers.ProductionManagement
{
    [Route("api/ProductionManagement/[controller]")]
    [ApiController]
    public class ProductionReportsController : AlnaseejErpController
    {
        private readonly IProductionReportsServices _ProductionReportsServices;
        public ProductionReportsController(IProductionReportsServices ProductionReportsServices)
        {
            _ProductionReportsServices = ProductionReportsServices;
        }

        [HttpGet("GetProductionWorkerSearchByCatId")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_ProductionWorkerSearchDto>>), 200)]
        public IActionResult GetProductionWorkerSearchByCatId(int workerCatId, int pageNum = 1, int pageSize = 10)
        {
            var result = _ProductionReportsServices.GetproductionWorkerByCatId(workerCatId, pageNum, pageSize);
            return Success(result);
        }
        [HttpGet("GetProductionworkerOrder")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_ProductionWorkerOrderDto>>), 200)]
        public IActionResult GetProductionworkerOrder(int workerCatId, DateTime Datefrom, DateTime Dateto , int pageNum = 1, int pageSize = 10)
        {
            Datefrom = Datefrom == DateTime.MinValue ? DateTime.Now.AddYears(-2) : Datefrom;
            Dateto = Dateto == DateTime.MinValue ? DateTime.Now : Dateto;

            var result = _ProductionReportsServices.GetProductionworkerOrder(workerCatId, pageNum, pageSize,Datefrom,Dateto);
            return Success(result);
        }
        [HttpGet("GetProductionWorkerOrderTotal")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_ProductionWorkerOrderTotalDto>>), 200)]
        public IActionResult GetProductionWorkerOrderTotal(int workerCatId, DateTime Datefrom, DateTime Dateto,Decimal WorkerPieceCost, int pageNum = 1, int pageSize = 10)
        {
            Datefrom = Datefrom == DateTime.MinValue ? DateTime.Now.AddYears(-2) : Datefrom;
            Dateto = Dateto == DateTime.MinValue ? DateTime.Now : Dateto;
            var result = _ProductionReportsServices.GetProductionWorkerOrderTotal(workerCatId, pageNum, pageSize, Datefrom, Dateto , WorkerPieceCost);
            return Success(result);
        }
        [HttpGet("GetProductionWorkerOrderCost")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_ProductionOrderCostDto>>), 200)]
        public IActionResult GetProductionWorkerOrderCost(int BranchId, DateTime Datefrom, DateTime Dateto, Boolean CustomerDelivery, int pageNum = 1, int pageSize = 10)
        {
            Datefrom = Datefrom == DateTime.MinValue ? DateTime.Now.AddYears(-2) : Datefrom;
            Dateto = Dateto == DateTime.MinValue ? DateTime.Now : Dateto;
            var result = _ProductionReportsServices.GetProductionWorkerOrderCost(BranchId, pageNum, pageSize, Datefrom, Dateto, CustomerDelivery);
            return Success(result);
        }
    }
    }
