using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Core.Services.Administration.ListOfValues.Abstraction;
using AlnaseejErp.Domain.DTOs.Administration.UserGroups;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
using AlnaseejErp.Core.Services.AccountingManagement.ListOfValues.Abstraction;

namespace AlnaseejErp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
  //  [Authorize]
    public partial class ListOfValuesController : AlnaseejErpController
    {
        private readonly IListOfValuesServices _listOfValuesServices;
        private readonly IAccountingListOfValuesServices _accountingListOfValuesServices;
        public ListOfValuesController(IListOfValuesServices listOfValuesServices, IAccountingListOfValuesServices accountingListOfValuesServices)
        {
            _listOfValuesServices = listOfValuesServices;
            _accountingListOfValuesServices = accountingListOfValuesServices;
        }

        [HttpGet("GetUserListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetUserListOfValues()
        {
            var result = await _listOfValuesServices.GetUserListOfValues();
            return Success(result);
        }
        
        [HttpGet("GetProductionOperationLisOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetProductionOperationLisOfValues()
        {
            var result = await _listOfValuesServices.GetProductionOperationLisOfValues();
            return Success(result);
        }
       
        [HttpGet("GetModelTypeDetailsLisOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetModelTypeDetailsLisOfValues(int? modelTypeId)
        {
            var result = await _listOfValuesServices.GetModelTypeDetailsLisOfValues(modelTypeId);
            return Success(result);
        }
        
        [HttpGet("GetGroupPagePermissionsListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetGroupPagePermissionsListOfValues()
        {
            var result = await _listOfValuesServices.GetGroupPagePermissionsListOfValues();
            return Success(result);
        }

        [HttpGet("GetUnitMeasurementListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetUnitMeasurementListOfValues()
        {
            var result = await _listOfValuesServices.GetUnitMeasurementListOfValues();
            return Success(result);
        }

        [HttpGet("GetEmployeeListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetEmployeeListOfValues()
        {
            var result = await _listOfValuesServices.GetEmployeeListOfValues();
            return Success(result);
        }

        [HttpGet("GetNewWorker")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetNewWorker()
        {
            var result = await _listOfValuesServices.GetNewWorker();
            return Success(result);
        }

        [HttpGet("GetUserItemGroupListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetUserItemGroupListOfValues()
        {
            var result = await _listOfValuesServices.GetUserItemGroupListOfValues();
            return Success(result);
        }

        [HttpGet("GetBranchListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetBranchListOfValues(int UIG_ID)
        {
            var result = await _listOfValuesServices.GetBranchListOfValues(UIG_ID);
            return Success(result);
        }
        
        [HttpGet("GetBranchListOfValuesActive")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetBranchListOfValuesActive()
        {
            var result = await _listOfValuesServices.GetBranchListOfValuesActive();
            return Success(result);
        }

        [HttpGet("GetGroupsListActive")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetGroupsListActive()
        {
            var result = await _listOfValuesServices.GetGroupsListActive();
            return Success(result);
        }

        [HttpGet("GetFabricGroupsListActive")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetFabricGroupsListActive()
        {
            var result = await _listOfValuesServices.GetFabricGroupsListActive();
            return Success(result);
        }

        [HttpGet("GetOfferReasonsListActive")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetOfferReasonsListActive()
        {
            var result = await _listOfValuesServices.GetOfferReasonsListActive();
            return Success(result);
        }
        
        [HttpGet("GetOfferTypesListActive")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetOfferTypesListActive()
        {
            var result = await _listOfValuesServices.GetOfferTypesListActive();
            return Success(result);
        }

        [HttpGet("GetItemsListActive")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetItemsListOfValuesActive()
        {
            var result = await _listOfValuesServices.GetItemsListOfValuesActive();
            return Success(result);
        }
        
        [HttpGet("GetSubItemsLisOfValuesById")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetSubItemsLisOfValuesById(int id)
        {
            var result = await _listOfValuesServices.GetSubItemsLisOfValuesById(id);
            return Success(result);
        }

        [HttpGet("GetCountryListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetCountryListOfValues()
        {
            var result = await _listOfValuesServices.GetCountryListOfValues();
            return Success(result);
        }

        [HttpGet("GetStateListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetStateListOfValues()
        {
            var result = await _listOfValuesServices.GetStateListOfValues();
            return Success(result);
        }

        [HttpGet("GetDepartmentListOfValuesByBranchID")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetDepartmentListOfValuesByBranchID(int? branchID)
        {
            var result = await _listOfValuesServices.GetDepartmentListOfValues(branchID);
            return Success(result);
        }
        
        [HttpGet("GetDepartmentListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetDepartmentListOfValues()
        {
            var result = await _listOfValuesServices.GetDepartmentListOfValues();
            return Success(result);
        }

        [HttpGet("GetSectionListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetSectionListOfValues()
        {
            var result = await _listOfValuesServices.GetSectionListOfValues();
            return Success(result);
        }

        [HttpGet("GetCityListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetCityListOfValues()
        {
            var result = await _listOfValuesServices.GetCityListOfValues();
            return Success(result);
        }
        
        [HttpGet("GetLanguageListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public IActionResult GetLanguageListOfValues()
        {
            var result = new List<CommonSimpleDTO>()
            {
                new CommonSimpleDTO {Id = 1, Name = "English"},
                new CommonSimpleDTO {Id = 2, Name = "Arabic"},
            };
            return Success(result);
        }
        
        [HttpGet("GetGenderListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public IActionResult GetGenderListOfValues()
        {
            var result = new List<CommonSimpleDTO>()
            {
                new CommonSimpleDTO {Id = 0, Name = "Male"},
                new CommonSimpleDTO {Id = 1, Name = "Female"},
            };
            return Success(result);
        }

        [HttpGet("GetGroupListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetGroupListOfValues()
        {
            var result = await _listOfValuesServices.GetGroupListOfValues();
            return Success(result);
        }

        [HttpGet("GetNominationTypeListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetNominationTypeListOfValues()
        {
            var result = await _listOfValuesServices.GetNominationTypeListOfValues();
            return Success(result);
        }

        [HttpGet("GetNationalityListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetNationalityListOfValues()
        {
            var result = await _listOfValuesServices.GetNationalityListOfValues();
            return Success(result);
        }

        [HttpGet("GetSocialStatusListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetSocialStatusListOfValues()
        {
            var result = await _listOfValuesServices.GetSocialStatusListOfValues();
            return Success(result);
        }

        [HttpGet("GetAccountListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetAccountListOfValues()
        {
            var result = await _listOfValuesServices.GetAccountListOfValues();
            return Success(result);
        }

        [HttpGet("GetCostingTypeListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetCostingTypeListOfValues()
        {
            var result = await _listOfValuesServices.GetCostingTypeListOfValues();
            return Success(result);
        }

        [HttpGet("GetStoreTypeListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetStoreTypeListOfValues()
        {
            var result = await _listOfValuesServices.GetStoreTypeListOfValues();
            return Success(result);
        }
        
        [HttpGet("GetStoreListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetStoreListOfValues(int branchId)
        {
            var result = await _listOfValuesServices.GetStoreListOfValues(branchId);
            return Success(result);
        }
        
        [HttpGet("GetLocationListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetLocationListOfValues(int StoreId)
        {
            var result = await _listOfValuesServices.GetLocationListOfValues(StoreId);
            return Success(result);
        }

        [HttpGet("GetWithdrawTypes")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetWithdrawTypes()
        {
            var result = await _listOfValuesServices.GetWithdrawTypes();
            return Success(result);
        }
        
        [HttpGet("GetItemsListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetItemsListOfValues()
        {
            int UIG_ID = 1;//UIG_ID of the current user 
            var result = await _listOfValuesServices.GetItemsByUIG_ID(UIG_ID);
            return Success(result);
        }
        
        [HttpGet("GetSuppliersListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetSuppliers()
        {
            
            var result = await _listOfValuesServices.GetSuppliers();
            return Success(result);
        }

        [HttpGet("GetSubStoreListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetSubStoreListOfValues(int branchId, int storeID)
        {
            var result = await _listOfValuesServices.GetSubStoreListOfValues(branchId, storeID);
            return Success(result);
        }

        [HttpGet("GetManProductionCost")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetManProductionCost()
        {
            var result = await _listOfValuesServices.GetProductionCost();
            return Success(result);
        }
        
        [HttpGet("GetProductionLine")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetProductionLine()
        {
            var result = await _listOfValuesServices.GetProductionLine();
            return Success(result);
        }

        [HttpGet("GetProductionOperation")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetProductionOperation()
        {
            var result = await _listOfValuesServices.GetProductionOperation();
            return Success(result);
        }

        [HttpGet("GetCollarOption")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetTblCollarOption()
        {
            var result = await _listOfValuesServices.GetTblCollarOption();
            return Success(result);
        }

        [HttpGet("GetHashwaOption")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetTblHashwaOption()
        {
            var result = await _listOfValuesServices.GetTblHashwaOption();
            return Success(result);
        }
        
        [HttpGet("GetButtonOption")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetButtonOption()
        {
            var result = await _listOfValuesServices.GetButtonOption();
            return Success(result);
        }
       
        [HttpGet("GetKabakOption")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetKabakOption()
        {
            var result = await _listOfValuesServices.GetKabakOption();
            return Success(result);
        }
        
        [HttpGet("GetSidePocketOption")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetSidePocketOption()
        {
            var result = await _listOfValuesServices.GetSidePocketOption();
            return Success(result);
        }
        
        [HttpGet("GetSleeveJabzourOption")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetSleeveJabzourOption()
        {
            var result = await _listOfValuesServices.GetSleeveJabzourOption();
            return Success(result);
        }
        
        [HttpGet("GetTaktakOption")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetTaktakOption()
        {
            var result = await _listOfValuesServices.GetTaktakOption();
            return Success(result);
        }
        
        [HttpGet("GetPocketOption")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetTblPocketOption()
        {
            var result = await _listOfValuesServices.GetTblPocketOption();
            return Success(result);
        }
        
        [HttpGet("GetSleeveOption")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GeGetTblSleeveOption()
        {
            var result = await _listOfValuesServices.GetTblSleeveOption();
            return Success(result);
        }
        
        [HttpGet("GetZarzoorOption")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetTblZarzoorOption()
        {
            var result = await _listOfValuesServices.GetTblZarzoorOption();
            return Success(result);
        }

        [HttpGet("GetCashTypeListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetCachTypeListOfValues()
        {
            var result = await _listOfValuesServices.GetCachTypeListOfValues();
            return Success(result);
        }

        [HttpGet("GetThobeName")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetThobeName()
        {
            var result = await _listOfValuesServices.GetThobeName();
            return Success(result);
        }
      
        [HttpGet("GetModelTypeListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetModelTypeListOfValues()
        {
            var result = await _listOfValuesServices.GetModelTypeListOfValues();
            return Success(result);
        }

        [HttpGet("GetProductionWorkerCategory")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetProductionWorkerCategory()
        {
            var result = await _listOfValuesServices.GetProductionWorkersCategory();
            return Success(result);
        }
        
        [HttpGet("GetProductionWorkersByCategory")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetProductionWorkersByCategory(int workerCategoryId)
        {
            var result = await _listOfValuesServices.GetProductionWorkersByCategory(workerCategoryId);
            return Success(result);
        }
        
        [HttpGet("GetThobeSize")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetThobeSize()
        {
            var result = await _listOfValuesServices.GetThobeSize();
            return Success(result);
        }

        [HttpGet("GetFabricTypes")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetFabricTypes()
        {
            var result = await _listOfValuesServices.GetFabricTypes();
            return Success(result);
        }

        [HttpGet("GetTatreezOptions")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetTatreezOptions()
        {
            var result = await _listOfValuesServices.GetTatreezOptions();
            return Success(result);
        }

        [HttpGet("GetMeasurementsByItemType")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetMeasurementsByItemType(int type)
        {
            var result = await _listOfValuesServices.GetMeasurementsByItemType(type);
            return Success(result);
        }

        [HttpGet("GetproductionOperationsTypesListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetproductionOperationsTypesListOfValues()
        {
            var result = await _listOfValuesServices.GetproductionOperationsTypesListOfValues();
            return Success(result);
        }

        [HttpGet("GetUsersListSalesmanActive")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetUsersListSalesmanActive(int branchId)
        {
            var result = await _listOfValuesServices.GetUsersListSalesmanActive(branchId);
            return Success(result);
        }

        [HttpGet("GetProductionItems")]
        [ProducesResponseType(typeof(GenericResponse<List<ProductionItemSimpleDTO>>), 200)]
        public async Task<IActionResult> GetProductionItems()
        {
            var result = await _listOfValuesServices.GetProductionItems();
            return Success(result);
        }
    }
}
