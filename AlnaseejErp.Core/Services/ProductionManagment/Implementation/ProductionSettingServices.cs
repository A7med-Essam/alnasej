//using AlnaseejErp.Core.Services.ProductionManagment.Abstraction;
//using AlnaseejErp.Domain.Abstraction.ProductionManagement;
//using AlnaseejErp.Domain.DTOs.ProductionManagement;
//using AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionSetting;
//using AutoMapper;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace AlnaseejErp.Core.Services.ProductionManagment.Implementation
//{
//    public class ProductionSettingServices : IProductionSettingServices
//    {
//        private readonly IProductionSettingRepository _productionSettingRepository;
//        private readonly IMapper _mapper;

//        public ProductionSettingServices(IProductionSettingRepository productionSettingRepository, IMapper mapper)
//        {
//            _productionSettingRepository = productionSettingRepository;
//            _mapper = mapper;
//        }

//        public async Task<List<ProductionSettingDto>> GetProductionSetting(ProductionSettingParameterDto parameters)
//        {
//            try
//            {
//                var query = await _productionSettingRepository.GetAllAsync();
//                if(parameters.ID != null && parameters.ID != 0)
//                {
//                    query = query.Where(s => s.Id == parameters.ID);
//                }
//                if (parameters.OperationID != null && parameters.OperationID != 0)
//                {
//                    query = query.Where(s => s.OperationId == parameters.OperationID);
//                }
//                if (parameters.BranchID != null && parameters.BranchID != 0)
//                {
//                    query = query.Where(s => s.BranchId == parameters.BranchID);
//                }
//                if (parameters.StoreOut != null && parameters.StoreOut != 0)
//                {
//                    query = query.Where(s => s.StoreOut == parameters.StoreOut);
//                }
//                if (parameters.SubStoreOut != null && parameters.SubStoreOut != 0)
//                {
//                    query = query.Where(s => s.SubStoreOut == parameters.SubStoreOut);
//                }
//                if (parameters.StoreIN != null && parameters.StoreIN != 0)
//                {
//                    query = query.Where(s => s.StoreIn == parameters.StoreIN);
//                }
//                if (parameters.SubStoreIN != null && parameters.SubStoreIN != 0)
//                {
//                    query = query.Where(s => s.SubStoreIn == parameters.SubStoreIN);
//                }
//                if (parameters.StoreFinish != null && parameters.StoreFinish != 0)
//                {
//                    query = query.Where(s => s.StoreFinish == parameters.StoreFinish);
//                }
//                if (parameters.SubStoreFinish != null && parameters.SubStoreFinish != 0)
//                {
//                    query = query.Where(s => s.SubStoreFinish == parameters.SubStoreFinish);
//                }
//                if (parameters.Active != null)
//                {
//                    query = query.Where(s => s.Active == parameters.Active);
//                }
//                if (parameters.IsDeleted != null)
//                {
//                    query = query.Where(s => s.IsDeleted == parameters.IsDeleted);
//                }

//                return _mapper.Map<List<ProductionSettingDto>>(query);
//            }
//            catch(Exception ex)
//            {
//                return null;
//            }
//        }
//    }
//}
