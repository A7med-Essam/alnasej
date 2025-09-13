using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.Administration.ListOfValues.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Abstraction.OfferManagment;
using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.ProductionManagement;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Enum;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Services.Administration.ListOfValues.Implementation
{
    public class ListOfValuesServices : IListOfValuesServices
    {
        private readonly IMapper _mapper;
        private readonly IUsersRepository _usersRepository;
        private readonly IUserGroupsRepository _userGroupsRepository;
        private readonly IMeasurementUnitRepository _measurementUnitRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IBranchesRepository _branchesRepository;
        private readonly IUserItemGroupRepository _userItemGroupRepository;
        private readonly ICountryRepository _countryRepository;
        private readonly IStateRepository _stateRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly INominationTypeRepository _nominationTypeRepository;
        private readonly INationalityRepository _nationalityRepository;
        private readonly ISocialStatusRepository _socialStatusRepository;
        private readonly IAccountRepository _accountRepository;
        private readonly ICostingTypeRepository _costingTypeRepository;
        private readonly IStoreTypeRepository _storeTypeRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly ILocationRepository _locationRepository;
        private readonly ICityRepository _cityRepository;
        private readonly IGroupRepository _groupRepository;
        private readonly IOfferReasonRepository _OfferReasonRepository;
        private readonly IOfferTypeRepository _OfferTypeRepository;
        private readonly ICachTypeRepository _cachTypeRepository;
        private readonly ISectionRepository _sectionRepository;
        private readonly IWithdrawTypeRepository _withdrawTypeRepository;
        private readonly IItemRepository _itemRepository;
        private readonly ISupplierRepository _supplierRepository;
        private readonly ISubStoreRepository _subStoreRepository;
        private readonly IThobeSizesRepository _thobeSizesRepository;
        private readonly IProductionOperationRepository _productionOperationRepository;
        private readonly IManCostRepository _MancostRepository;
        private readonly IProductionLineRepository _productiolinerepository;
        private readonly ICollaroptionsRepository _collaroptionsRepository;
        private readonly IHashwaoptionsRepository _hashwaoptionsRepository;
        private readonly IKabakOptionRepository _kabakOptionRepository;
        private readonly IPocketOptionRepository _pocketOptionRepository;
        private readonly ISidePocketOptionsRepository _sidePocketOptionsRepository;
        private readonly ISleeveJabzourOptionsRepository _sleeveJabzourOptionsRepository;
        private readonly ISleeveOptionsRepository _sleeveOptionsRepository;
        private readonly ITaktakOptionRepository _taktakOptionRepository;
        private readonly IZarzoorOptionRepository _zarzoorOptionRepository;
        private readonly IThobeAccessoryRepository _thobeAccessoryRepository;
        private readonly IButtonOptionsRepository _buttonOptionsRepository;
        private readonly ITatreezOptionsRepository _tatreezeOptionsrepository;
        private readonly IModelTypeRepository _modelTypeRepository;
        private readonly IModelTypeDetailRepository _modelTypeDetailRepository;
        private readonly IProductionWorkerCategoryRepository _productionWorkerCategoryRepository;
        private readonly IProductionWorkerRepository _productionWorkerRepository;
        private readonly IFabricTypeRepository _fabricTypeRepository;
        private readonly IManItemForProductionRepository _manItemForProductionRepository;
        private readonly IManItemPropertyRepository _manItemPropertyRepository;
        private readonly IProductionOperationsTypeRepository _productionOperationsTypeRepository;
        private readonly IManOrderDtlRepository _manOrderDtlRepository;
        private readonly IUserRepository _userRepository;


        public ListOfValuesServices(IUserRepository userRepository, IModelTypeRepository modelTypeRepository, ITatreezOptionsRepository tatreezOptionsRepository, IButtonOptionsRepository buttonOptionsRepository
            , ICollaroptionsRepository collaroptionsRepository
            , IHashwaoptionsRepository hashwaoptionsRepository
            , IKabakOptionRepository kabakOptionRepository
            , IPocketOptionRepository pocketOptionRepository
            , ISidePocketOptionsRepository sidePocketOptionsRepository
            , ISleeveJabzourOptionsRepository sleeveJabzourOptionsRepository
            , ISleeveOptionsRepository sleeveOptionsRepository
            , ITaktakOptionRepository taktakOptionRepository
            , IZarzoorOptionRepository zarzoorOptionRepository
            , IThobeAccessoryRepository thobeAccessoryRepository
            , IProductionLineRepository productionLineRepository
            , IManCostRepository manCostRepository
            , IUsersRepository usersRepository
            , IMeasurementUnitRepository measurementUnitRepository
            , IMapper mapper
            , IUserGroupsRepository groupsRepository
            , IEmployeeRepository employeeRepository
            , IBranchesRepository branchesRepository
            , IUserItemGroupRepository userItemGroupRepository
            , ICountryRepository countryRepository
            , IStateRepository stateRepository
            , IDepartmentRepository departmentRepository
            , INominationTypeRepository nominationTypeRepository
            , INationalityRepository nationalityRepository
            , ISocialStatusRepository socialStatusRepository
            , IAccountRepository accountRepository
            , ICostingTypeRepository costingTypeRepository
            , IStoreTypeRepository storeTypeRepository
            , IStoreRepository storeRepository
            , ILocationRepository locationRepository
            , ICityRepository cityRepository
            , IGroupRepository groupRepository
            , IOfferReasonRepository offerReasonRepository
            , IOfferTypeRepository offerTypeRepository
            , ISectionRepository sectionRepository
            , ICachTypeRepository cachTypeRepository
            , IWithdrawTypeRepository withdrawTypeRepository
            , IItemRepository itemRepository
            , ISupplierRepository supplierRepository
            , ISubStoreRepository subStoreRepository
            , IThobeSizesRepository thobeSizesRepository
            , IProductionOperationRepository productionOperationRepository
            , IModelTypeDetailRepository modelTypeDetailRepository
            , IProductionWorkerRepository productionWorkerRepository
            , IProductionWorkerCategoryRepository productionWorkerCategoryRepository
            , IFabricTypeRepository fabricTypeRepository
            , IManItemForProductionRepository manItemForProductionRepository
            , IManItemPropertyRepository manItemPropertyRepository
            , IProductionOperationsTypeRepository productionOperationsTypeRepository
            , Domain.Abstraction.ProductionManagement.IManOrderDtlRepository manOrderDtlRepository
        )
        {
            _userRepository = userRepository;
            _modelTypeRepository = modelTypeRepository;
            _itemRepository = itemRepository;
            _tatreezeOptionsrepository = tatreezOptionsRepository;
            _collaroptionsRepository = collaroptionsRepository;
            _buttonOptionsRepository = buttonOptionsRepository;
            _hashwaoptionsRepository = hashwaoptionsRepository;
            _kabakOptionRepository = kabakOptionRepository;
            _pocketOptionRepository = pocketOptionRepository;
            _sidePocketOptionsRepository = sidePocketOptionsRepository;
            _sleeveJabzourOptionsRepository = sleeveJabzourOptionsRepository;
            _sleeveOptionsRepository = sleeveOptionsRepository;
            _taktakOptionRepository = taktakOptionRepository;
            _thobeAccessoryRepository = thobeAccessoryRepository;
            _zarzoorOptionRepository = zarzoorOptionRepository;
            _MancostRepository = manCostRepository;
            _usersRepository = usersRepository;
            _measurementUnitRepository = measurementUnitRepository;
            _mapper = mapper;
            _userGroupsRepository = groupsRepository;
            _employeeRepository = employeeRepository;
            _branchesRepository = branchesRepository;
            _userItemGroupRepository = userItemGroupRepository;
            _countryRepository = countryRepository;
            _stateRepository = stateRepository;
            _departmentRepository = departmentRepository;
            _nominationTypeRepository = nominationTypeRepository;
            _nationalityRepository = nationalityRepository;
            _socialStatusRepository = socialStatusRepository;
            _accountRepository = accountRepository;
            _costingTypeRepository = costingTypeRepository;
            _storeTypeRepository = storeTypeRepository;
            _storeRepository = storeRepository;
            _locationRepository = locationRepository;
            _cityRepository = cityRepository;
            _groupRepository = groupRepository;
            _OfferReasonRepository = offerReasonRepository;
            _OfferTypeRepository = offerTypeRepository;
            _sectionRepository = sectionRepository;
            _cachTypeRepository = cachTypeRepository;
            _withdrawTypeRepository = withdrawTypeRepository;
            _itemRepository = itemRepository;
            _supplierRepository = supplierRepository;
            _subStoreRepository = subStoreRepository;
            _thobeSizesRepository = thobeSizesRepository;
            _productionOperationRepository = productionOperationRepository;
            _productiolinerepository = productionLineRepository;
            _modelTypeDetailRepository = modelTypeDetailRepository;
            _productionWorkerRepository = productionWorkerRepository;
            _productionWorkerCategoryRepository = productionWorkerCategoryRepository;
            _fabricTypeRepository = fabricTypeRepository;
            _manItemForProductionRepository = manItemForProductionRepository;
            _manItemPropertyRepository = manItemPropertyRepository;
            _productionOperationsTypeRepository = productionOperationsTypeRepository;
            _manOrderDtlRepository = manOrderDtlRepository;
        }

        public async Task<List<CommonSimpleDTO>> GetGroupPagePermissionsListOfValues()
        {
            var user = _userGroupsRepository.GetAll(a => !a.IsDeleted).OrderBy(x => x.Groupid).ToList();
            return _mapper.Map<List<CommonSimpleDTO>>(user);
        }

        public async Task<List<CommonSimpleDTO>> GetUnitMeasurementListOfValues()
        {
            var Measurmentunit = await _measurementUnitRepository.GetAllAsync(a => !a.IsDeleted);
            return _mapper.Map<List<CommonSimpleDTO>>(Measurmentunit.OrderBy(mu => mu.FName).ToList());
        }

        public async Task<List<CommonSimpleDTO>> GetUserListOfValues()
        {
            var user = _usersRepository.GetAll(a => a.Statusid == 1).OrderBy(x => x.Userid).ToList();
            return _mapper.Map<List<CommonSimpleDTO>>(user);
        }

        public async Task<List<CommonSimpleDTO>> GetEmployeeListOfValues()
        {
            var employees = await _employeeRepository.GetAllAsync(e => !e.FDeleted.Value);
            return _mapper.Map<List<CommonSimpleDTO>>(employees);
        }
        public async Task<List<CommonSimpleDTO>> GetNewWorker()
        {
            var workerIds = _productionWorkerRepository.GetAll().Select(x => x.WorkerId);
            var employees = await _employeeRepository.GetAllAsync(e => !e.FDeleted.Value && !workerIds.Contains(e.FId));
            return _mapper.Map<List<CommonSimpleDTO>>(employees);
        }

        public async Task<List<CommonSimpleDTO>> GetUserItemGroupListOfValues()
        {
            var userItemGroups = await _userItemGroupRepository.GetAllAsync(e => !e.IsDeleted);
            return _mapper.Map<List<CommonSimpleDTO>>(userItemGroups);
        }

        public async Task<List<CommonSimpleDTO>> GetBranchListOfValues(int? userItemGroupID)
        {
            IQueryable<TblBranch> branches = await _branchesRepository.GetAllAsync(b => !b.FDeleted.Value);
            if (userItemGroupID != null)
                branches = branches.Where(b => b.UigId == userItemGroupID);
            return _mapper.Map<List<CommonSimpleDTO>>(branches);
        }

        public async Task<List<CommonSimpleDTO>> GetBranchListOfValuesActive()
        {
            IQueryable<TblBranch> branches = await _branchesRepository.GetAllAsync(b => !b.FDeleted.Value && b.Active.Value);
            return _mapper.Map<List<CommonSimpleDTO>>(branches);
        }

        public async Task<List<CommonSimpleDTO>> GetGroupsListActive()
        {
            IQueryable<TblGroup> groups = await _groupRepository.GetAllAsync(b => !b.FDeleted.Value && b.FId.ToString().StartsWith("2"));
            return _mapper.Map<List<CommonSimpleDTO>>(groups);
        }
        public async Task<List<CommonSimpleDTO>> GetFabricGroupsListActive()
        {
            IQueryable<TblGroup> groups = await _groupRepository.GetAllAsync(b => !b.FDeleted.Value && b.FId.ToString().StartsWith("101"));
            return _mapper.Map<List<CommonSimpleDTO>>(groups);
        }

        public async Task<List<CommonSimpleDTO>> GetOfferReasonsListActive()
        {
            IQueryable<OfferReason> offerReasons = await _OfferReasonRepository.GetAllAsync();
            return _mapper.Map<List<CommonSimpleDTO>>(offerReasons);
        }

        public async Task<List<CommonSimpleDTO>> GetOfferTypesListActive()
        {
            IQueryable<OfferType> offerType = await _OfferTypeRepository.GetAllAsync();
            return _mapper.Map<List<CommonSimpleDTO>>(offerType);
        }

        public async Task<List<CommonSimpleDTO>> GetCountryListOfValues()
        {
            var countries = await _countryRepository.GetAllAsync(c => !c.IsDeleted);
            return _mapper.Map<List<CommonSimpleDTO>>(countries);
        }

        public async Task<List<CommonSimpleDTO>> GetStateListOfValues()
        {
            var states = await _stateRepository.GetAllAsync(s => !s.IsDeleted);
            return _mapper.Map<List<CommonSimpleDTO>>(states);
        }

        public async Task<List<CommonSimpleDTO>> GetDepartmentListOfValues(int? branchID)
        {
            IQueryable<HrDepartment> departments = await _departmentRepository.GetAllAsync(d => !d.IsDeleted);
            if (branchID != null)
                departments = departments.Where(d => d.BranchId == branchID);
            return _mapper.Map<List<CommonSimpleDTO>>(departments);
        }

        public async Task<List<CommonSimpleDTO>> GetNominationTypeListOfValues()
        {
            var nominationTypes = await _nominationTypeRepository.GetAllAsync(n => !n.IsDeleted);
            return _mapper.Map<List<CommonSimpleDTO>>(nominationTypes);
        }

        public async Task<List<CommonSimpleDTO>> GetNationalityListOfValues()
        {
            var nationalities = await _nationalityRepository.GetAllAsync(n => !n.IsDeleted);
            return _mapper.Map<List<CommonSimpleDTO>>(nationalities);
        }

        public async Task<List<CommonSimpleDTO>> GetSocialStatusListOfValues()
        {
            var socialStatus = await _socialStatusRepository.GetAllAsync(n => !n.IsDeleted);
            return _mapper.Map<List<CommonSimpleDTO>>(socialStatus);
        }

        public async Task<List<CommonSimpleDTO>> GetAccountListOfValues()
        {
            var accounts = await _accountRepository.GetAllAsync(n => !n.IsDeleted);
            return _mapper.Map<List<CommonSimpleDTO>>(accounts);
        }

        public async Task<List<CommonSimpleDTO>> GetCostingTypeListOfValues()
        {
            var costingTypes = await _costingTypeRepository.GetAllAsync();
            return _mapper.Map<List<CommonSimpleDTO>>(costingTypes);
        }

        public async Task<List<CommonSimpleDTO>> GetStoreTypeListOfValues()
        {
            var storeTypes = await _storeTypeRepository.GetAllAsync();
            return _mapper.Map<List<CommonSimpleDTO>>(storeTypes);
        }

        public async Task<List<CommonSimpleDTO>> GetStoreListOfValues(int branchId)
        {
            var stores = await _storeRepository.GetAllAsync(L => L.FBranchId == branchId);
            return _mapper.Map<List<CommonSimpleDTO>>(stores);
        }

        public async Task<List<CommonSimpleDTO>> GetLocationListOfValues(int storeId)
        {
            var locations = await _locationRepository.GetAllAsync(L => L.FStoreCode == storeId);
            return _mapper.Map<List<CommonSimpleDTO>>(locations);
        }

        public async Task<List<CommonSimpleDTO>> GetCityListOfValues()
        {
            var cityListOfValues = await _cityRepository.GetAllAsync(a => !a.IsDeleted);
            return _mapper.Map<List<CommonSimpleDTO>>(cityListOfValues.OrderBy(mu => mu.ArabicName).ToList());
        }

        public async Task<List<CommonSimpleDTO>> GetGroupListOfValues()
        {
            var groupListOfValues = await _groupRepository.GetAllAsync(a => !a.FDeleted.Value);
            return _mapper.Map<List<CommonSimpleDTO>>(groupListOfValues.OrderBy(mu => mu.FName).ToList());
        }

        public async Task<List<CommonSimpleDTO>> GetSectionListOfValues()
        {
            var sectionListOfValues = await _sectionRepository.GetAllAsync(a => !a.IsDeleted);
            return _mapper.Map<List<CommonSimpleDTO>>(sectionListOfValues.OrderBy(mu => mu.ArabicName).ToList());
        }

        public async Task<List<CommonSimpleDTO>> GetDepartmentListOfValues()
        {
            var departments = await _departmentRepository.GetAllAsync(d => !d.IsDeleted);
            return _mapper.Map<List<CommonSimpleDTO>>(departments);
        }

        public async Task<List<CommonSimpleDTO>> GetItemsListOfValues()
        {
            var items = await _itemRepository.GetAllAsync(d => !d.FDeleted.Value);
            return _mapper.Map<List<CommonSimpleDTO>>(items);
        }
        public async Task<List<CommonSimpleDTO>> GetItemsListOfValuesActive()
        {

            var items = await _itemRepository.GetAllAsync(d => (d.Fitemtype == 3 || d.Fitemtype == 6 || d.Fitemtype == 6) && d.FActive == true && !d.FDeleted.Value);
            return _mapper.Map<List<CommonSimpleDTO>>(items);
        }

        public async Task<List<CommonSimpleDTO>> GetSubItemsLisOfValuesById(int? id)
        {
            IQueryable<TblItemsType> subitems = (IQueryable<TblItemsType>)await _itemRepository.GetAllAsync(d => !d.FDeleted.Value);
            if (id != null)
                subitems = subitems.Where(d => d.Fid == id);
            return _mapper.Map<List<CommonSimpleDTO>>(subitems);

        }

        public async Task<List<CommonSimpleDTO>> GetWithdrawTypes()
        {
            var withdrawTypes = await _withdrawTypeRepository.GetAllAsync(w => !w.IsDeleted);
            return _mapper.Map<List<CommonSimpleDTO>>(withdrawTypes);
        }

        public async Task<List<CommonSimpleDTO>> GetItemsByUIG_ID(int uIG_ID)
        {
            var items = await _itemRepository.GetAllAsync(i => i.UigId == uIG_ID);
            return _mapper.Map<List<CommonSimpleDTO>>(items);
        }

        public async Task<List<CommonSimpleDTO>> GetSuppliers()
        {
            var suppliers = await _supplierRepository.GetAllAsync();
            return _mapper.Map<List<CommonSimpleDTO>>(suppliers);
        }

        public async Task<List<CommonSimpleDTO>> GetSubStoreListOfValues(int branchId, int storeID)
        {
            var subStores = await _subStoreRepository.GetAllAsync(s => s.FBranchId == branchId && s.FStoreCode == storeID && !s.FDeleted);
            return _mapper.Map<List<CommonSimpleDTO>>(subStores);
        }
        public async Task<List<CommonSimpleDTO>> GetProductionCost()
        {
            var mancost = await _MancostRepository.GetAllAsync(a => !a.IsDeleted && a.Active == true);
            return _mapper.Map<List<CommonSimpleDTO>>(mancost);
        }

        public async Task<List<CommonSimpleDTO>> GetProductionLine()
        {
            var productionline = await _productiolinerepository.GetAllAsync(a => !a.IsDeleted && a.Active == true);
            return _mapper.Map<List<CommonSimpleDTO>>(productionline);

        }

        public async Task<List<CommonSimpleDTO>> GetTblCollarOption()
        {
            IQueryable<TblCollarOption> collars = await _collaroptionsRepository.GetAllAsync(b => !b.IsDeleted.Value && b.Active.Value);
            return _mapper.Map<List<CommonSimpleDTO>>(collars);
        }

        public async Task<List<CommonSimpleDTO>> GetTblHashwaOption()
        {
            IQueryable<TblHashwaOption> Hashwa = await _hashwaoptionsRepository.GetAllAsync(b => !b.IsDeleted.Value && b.Active.Value);
            return _mapper.Map<List<CommonSimpleDTO>>(Hashwa);
        }

        public async Task<List<CommonSimpleDTO>> GetButtonOption()
        {
            IQueryable<ButtonOption> buttons = await _buttonOptionsRepository.GetAllAsync(b => b.IsDeleted == false && b.Active == true);
            return _mapper.Map<List<CommonSimpleDTO>>(buttons);
        }

        public async Task<List<CommonSimpleDTO>> GetKabakOption()
        {
            IQueryable<KabakOption> kabak = await _kabakOptionRepository.GetAllAsync(b => b.IsDeleted == false && b.Active == true);
            return _mapper.Map<List<CommonSimpleDTO>>(kabak);
        }

        public async Task<List<CommonSimpleDTO>> GetSidePocketOption()
        {
            IQueryable<SidePocketOption> sidepocket = await _sidePocketOptionsRepository.GetAllAsync(b => !b.IsDeleted && b.Active == true);
            return _mapper.Map<List<CommonSimpleDTO>>(sidepocket);
        }

        public async Task<List<CommonSimpleDTO>> GetSleeveJabzourOption()
        {
            IQueryable<SleeveJabzourOption> sleevejabzour = await _sleeveJabzourOptionsRepository.GetAllAsync(s => s.IsDeleted == false && s.Active == true);
            return _mapper.Map<List<CommonSimpleDTO>>(sleevejabzour);
        }

        public async Task<List<CommonSimpleDTO>> GetTaktakOption()
        {
            IQueryable<TaktakOption> taktak = await _taktakOptionRepository.GetAllAsync(b => b.IsDeleted == false && b.Active == true);
            return _mapper.Map<List<CommonSimpleDTO>>(taktak);
        }

        public async Task<List<CommonSimpleDTO>> GetTblPocketOption()
        {
            IQueryable<TblPocketOption> pocketoptions = await _pocketOptionRepository.GetAllAsync(b => !b.IsDeleted == true && b.Active == true);
            return _mapper.Map<List<CommonSimpleDTO>>(pocketoptions);
        }

        public async Task<List<CommonSimpleDTO>> GetTblSleeveOption()
        {
            var sleeve = await _sleeveJabzourOptionsRepository.GetAllAsync(b => !b.IsDeleted == true && b.Active == true);
            return _mapper.Map<List<CommonSimpleDTO>>(sleeve);
        }

        public async Task<List<CommonSimpleDTO>> GetTblZarzoorOption()
        {
            var zarzoor = await _zarzoorOptionRepository.GetAllAsync(b => !b.IsDeleted.Value && b.Active.Value);
            return _mapper.Map<List<CommonSimpleDTO>>(zarzoor);
        }

        public async Task<List<CommonSimpleDTO>> GetThobeAccessory()
        {
            var Thobe = await _thobeAccessoryRepository.GetAllAsync(b => !b.IsDeleted == true && b.Active == true);
            return _mapper.Map<List<CommonSimpleDTO>>(Thobe);
        }
        public async Task<List<CommonSimpleDTO>> GetCachTypeListOfValues()
        {
            var cashTypes = await _cachTypeRepository.GetAllAsync(c => c.Active && !c.IsDeleted);
            return _mapper.Map<List<CommonSimpleDTO>>(cashTypes);
        }

        public async Task<List<CommonSimpleDTO>> GetThobeName()
        {
            var thobename = await _itemRepository.GetAllAsync(a => !a.FDeleted == true && a.FActive == true && ((a.FId >= 10101001 && a.FId <= 10101013) || a.FId == 10102001 || a.FId == 10108001));


            return _mapper.Map<List<CommonSimpleDTO>>(thobename);
        }

        public async Task<List<CommonSimpleDTO>> GetTatreezOptions()
        {
            var tatreeze = await _tatreezeOptionsrepository.GetAllAsync(a => !a.IsDeleted == true && a.Active == true);
            return _mapper.Map<List<CommonSimpleDTO>>(tatreeze);
        }

        public async Task<List<CommonSimpleDTO>> GetModelTypeListOfValues()
        {
            var ModelType = await _modelTypeRepository.GetAllAsync(a => !a.IsDeleted == true && a.IsActive == true);
            return _mapper.Map<List<CommonSimpleDTO>>(ModelType);
        }

        public async Task<List<CommonSimpleDTO>> GetProductionOperationLisOfValues()
        {
            var lisOfValues = await _productionOperationRepository.GetAllAsync(a => !a.IsDeleted == true && a.Active == true);
            return _mapper.Map<List<CommonSimpleDTO>>(lisOfValues);
        }

        public async Task<List<CommonSimpleDTO>> GetModelTypeDetailsLisOfValues(int? modelTypeId)
        {
            var modelTypeDetails = await _modelTypeDetailRepository.GetAllAsync(a => !a.IsDeleted == true && a.IsActive == true);
            if (modelTypeId.HasValue)
                modelTypeDetails = modelTypeDetails.Where(dtl => dtl.ModelTypeId == modelTypeId.Value);
            return _mapper.Map<List<CommonSimpleDTO>>(modelTypeDetails);
        }

        public async Task<List<CommonSimpleDTO>> GetProductionWorkersCategory()
        {
            var ProductionWorkers = await _productionWorkerCategoryRepository.GetAllAsync(a => !a.IsDeleted == true && a.Active == true);
            return _mapper.Map<List<CommonSimpleDTO>>(ProductionWorkers);
        }

        public async Task<List<CommonSimpleDTO>> GetProductionWorkersByCategory(int workerCategoryId)
        {
            var productionWorkers = await _productionWorkerRepository.GetAllAsync(a => !a.IsDeleted == true && a.Active == true && a.WorkerCategoryId == workerCategoryId);
            // var result = _mapper.Map<WorkerwithCategoryReturnDto>(WorkersBycategory);
            var employees = _employeeRepository.GetAll(e => productionWorkers.Any(x => x.WorkerId == e.FId)).AsEnumerable();
            return _mapper.Map<List<CommonSimpleDTO>>(employees);
        }


        public async Task<List<CommonSimpleDTO>> GetThobeSize()
        {
            var ModelType = await _thobeSizesRepository.GetAllAsync(a => !a.IsDeleted && a.Active);
            return _mapper.Map<List<CommonSimpleDTO>>(ModelType);
        }
        public async Task<List<CommonSimpleDTO>> GetProductionOperation()
        {
            var ModelType = await _productionOperationRepository.GetAllAsync(a => !a.IsDeleted && a.Active);
            return _mapper.Map<List<CommonSimpleDTO>>(ModelType);
        }

        public async Task<List<CommonSimpleDTO>> GetFabricTypes()
        {
            var fabricTypes = await _fabricTypeRepository.GetAllAsync(f => !f.IsDeleted && f.Active);
            return _mapper.Map<List<CommonSimpleDTO>>(fabricTypes);
        }

        public async Task<List<ProductionItemSimpleDTO>> GetProductionItems()
        {
            var thobes = await _manItemForProductionRepository.GetAllAsync(m => !m.FDeleted && m.FActive.Value);
            return _mapper.Map<List<ProductionItemSimpleDTO>>(thobes);
        }

        public async Task<List<CommonSimpleDTO>> GetMeasurementsByItemType(int type)
        {
            var measurements = await _manItemPropertyRepository.GetAllAsync(m => !m.IsDeleted && m.Active && m.SizeTypeId == type);
            return _mapper.Map<List<CommonSimpleDTO>>(measurements);
        }

        public async Task<List<CommonSimpleDTO>> GetproductionOperationsTypesListOfValues()
        {
            var user = _productionOperationsTypeRepository.GetAll(a => !a.IsDeleted && a.Active).OrderBy(x => x.Id).ToList();
            return _mapper.Map<List<CommonSimpleDTO>>(user);
        }

        public async Task<List<CommonSimpleDTO>> GetUsersListSalesmanActive(int id)
        {
            var user = await _userRepository.GetAllAsync(m => m.IsDeleted == false && m.Play == true && m.Statusid == 1 && m.BranchId == id);
            return _mapper.Map<List<CommonSimpleDTO>>(user);
        }

      
    }
}