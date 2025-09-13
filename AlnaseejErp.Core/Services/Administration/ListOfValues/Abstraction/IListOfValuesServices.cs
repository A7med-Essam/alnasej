using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.Services.Administration.ListOfValues.Abstraction
{
    public interface IListOfValuesServices
    {
        Task<List<CommonSimpleDTO>> GetUserListOfValues();
        Task<List<CommonSimpleDTO>> GetCityListOfValues();
        Task<List<CommonSimpleDTO>> GetGroupListOfValues();
        Task<List<CommonSimpleDTO>> GetSectionListOfValues();   
        Task<List<CommonSimpleDTO>> GetGroupPagePermissionsListOfValues();
        Task<List<CommonSimpleDTO>> GetUnitMeasurementListOfValues();
        Task<List<CommonSimpleDTO>> GetEmployeeListOfValues();
        Task<List<CommonSimpleDTO>> GetUserItemGroupListOfValues();
        Task<List<CommonSimpleDTO>> GetBranchListOfValues(int? userItemGroupID);
        Task<List<CommonSimpleDTO>> GetBranchListOfValuesActive();
        Task<List<CommonSimpleDTO>> GetGroupsListActive();
        Task<List<CommonSimpleDTO>> GetFabricGroupsListActive();
        Task<List<CommonSimpleDTO>> GetOfferReasonsListActive();
        Task<List<CommonSimpleDTO>> GetOfferTypesListActive();
        Task<List<CommonSimpleDTO>> GetProductionCost();
        Task<List<CommonSimpleDTO>> GetProductionLine();
        Task<List<CommonSimpleDTO>> GetCountryListOfValues();
        Task<List<CommonSimpleDTO>> GetStateListOfValues();
        Task<List<CommonSimpleDTO>> GetDepartmentListOfValues(int? branchID);
        Task<List<CommonSimpleDTO>> GetDepartmentListOfValues();
        Task<List<CommonSimpleDTO>> GetNominationTypeListOfValues();
        Task<List<CommonSimpleDTO>> GetNationalityListOfValues();
        Task<List<CommonSimpleDTO>> GetSocialStatusListOfValues();
        Task<List<CommonSimpleDTO>> GetAccountListOfValues();
        Task<List<CommonSimpleDTO>> GetCostingTypeListOfValues();
        Task<List<CommonSimpleDTO>> GetStoreTypeListOfValues();
        Task<List<CommonSimpleDTO>> GetItemsListOfValues();
        Task<List<CommonSimpleDTO>> GetItemsListOfValuesActive();
        Task<List<CommonSimpleDTO>> GetSubItemsLisOfValuesById(int? id);
        Task<List<CommonSimpleDTO>> GetProductionOperationLisOfValues();
        Task<List<CommonSimpleDTO>> GetModelTypeDetailsLisOfValues(int? modelTypeId);
        Task<List<CommonSimpleDTO>> GetStoreListOfValues(int brancheId);
        Task<List<CommonSimpleDTO>> GetLocationListOfValues(int storeId);
        Task<List<CommonSimpleDTO>> GetWithdrawTypes();
        Task<List<CommonSimpleDTO>> GetItemsByUIG_ID(int uIG_ID);
        Task<List<CommonSimpleDTO>> GetSuppliers();
        Task<List<CommonSimpleDTO>> GetSubStoreListOfValues(int branchId, int storeID);
        Task<List<CommonSimpleDTO>> GetTblCollarOption();
        Task<List<CommonSimpleDTO>> GetTblHashwaOption();
        Task<List<CommonSimpleDTO>> GetButtonOption();
        Task<List<CommonSimpleDTO>> GetKabakOption();
        Task<List<CommonSimpleDTO>> GetSidePocketOption();
        Task<List<CommonSimpleDTO>> GetSleeveJabzourOption();
        Task<List<CommonSimpleDTO>> GetTaktakOption();
        Task<List<CommonSimpleDTO>> GetTblPocketOption();
        Task<List<CommonSimpleDTO>> GetTblSleeveOption();
        Task<List<CommonSimpleDTO>> GetTblZarzoorOption();
        Task<List<CommonSimpleDTO>> GetThobeAccessory();
        Task<List<CommonSimpleDTO>> GetThobeName();
        Task<List<CommonSimpleDTO>> GetTatreezOptions();
        Task<List<CommonSimpleDTO>> GetModelTypeListOfValues();
        Task<List<CommonSimpleDTO>> GetProductionWorkersCategory();
        Task<List<CommonSimpleDTO>> GetProductionWorkersByCategory(int workerCategoryId);
        Task<List<CommonSimpleDTO>> GetCachTypeListOfValues();
        Task<List<CommonSimpleDTO>> GetThobeSize();
        Task<List<CommonSimpleDTO>> GetProductionOperation();
        Task<List<CommonSimpleDTO>> GetFabricTypes();
        Task<List<CommonSimpleDTO>> GetMeasurementsByItemType(int type);
        Task<List<CommonSimpleDTO>> GetproductionOperationsTypesListOfValues();
        Task<List<CommonSimpleDTO>> GetUsersListSalesmanActive(int id);
        Task<List<ProductionItemSimpleDTO>> GetProductionItems();
        Task<List<CommonSimpleDTO>> GetNewWorker();
    }
}