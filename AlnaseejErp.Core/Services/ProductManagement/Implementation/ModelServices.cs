using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Core.Repositories.ProductManagement;
using AlnaseejErp.Core.Services.ProductManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.DTOs.ProductManagement.Model;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Services.ProductManagement.Implementation
{
    public class ModelServices : IModelServices
    {
        private readonly ISpProductManagementRepository _SpProductManagementRepository;
        private readonly IManItemForProductionRepository _manItemForProductionRepository;
        private readonly IItemRepository _itemRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IManItemForProductionDtlRepostiory _manItemForProductionDtlRepostiory;
        private readonly IManItemProductionCostRepostiory _manItemProductionCostRepostiory;
        private readonly IManItemForProductionModelTypeDtlRepository _manItemForProductionModelTypeDtlRepository;
        private readonly IManCostRepository _manCostRepository;
        public ModelServices(IManCostRepository manCostRepository, 
            IManItemProductionCostRepostiory manItemProductionCostRepostiory, 
            ISpProductManagementRepository spProductManagementRepository, 
            IManItemForProductionModelTypeDtlRepository manItemForProductionModelTypeDtlRepository, 
            IUnitOfWork uow, 
            IMapper mapper, 
            IManItemForProductionRepository manItemForProductionRepository, 
            IItemRepository itemRepository, 
            IManItemForProductionDtlRepostiory manItemForProductionDtlRepostiory)
        {
            _uow = uow;
            _mapper = mapper;
            _SpProductManagementRepository = spProductManagementRepository;
            _manItemForProductionRepository = manItemForProductionRepository;
            _itemRepository = itemRepository;
            _manItemForProductionDtlRepostiory = manItemForProductionDtlRepostiory;
            _manItemProductionCostRepostiory = manItemProductionCostRepostiory;
            _manCostRepository = manCostRepository;
            _manItemForProductionModelTypeDtlRepository = manItemForProductionModelTypeDtlRepository;
        }

        public async Task<bool> CheckMain(int hfHdrId)
        {
            return _manItemForProductionDtlRepostiory.Get(a => a.HdrId == hfHdrId && a.Selected == true).Selected;
        }

        public Task<List<SP_ManItemForProductionHdrDto>> GetAllModel()
        {
            return _SpProductManagementRepository.GetAllModel();
        }

        public List<ProductionManItemDtlComponentDto> GetModelDetailComponents(int modelID)
        {
            return _SpProductManagementRepository.GetModelDetailComponents(modelID);
        }

        public async Task<bool> UpdateActive(bool active, int hfHdrId)
        {
            try
            {
                var manItemForProduction = _manItemForProductionRepository.Get(a => a.HdrId == hfHdrId);
                if (manItemForProduction != null)
                {
                    var item = _itemRepository.Get(a => a.FId == manItemForProduction.ItemId);
                    manItemForProduction.FActive = active;
                    manItemForProduction.FPosted = active;
                    item.FActive = active;
                    _itemRepository.UpdateAsync(item);
                    _manItemForProductionRepository.UpdateAsync(manItemForProduction);
                    return await _uow.SaveChangeAsync() > 0;
                }

                return false;

            }
            catch
            {
                return false;
            }


        }

        public async Task<bool> UpdateChkSaudi(bool saudi, int hfHdrId)
        {
            try
            {
                var manItemForProduction = _manItemForProductionRepository.Get(a => a.HdrId == hfHdrId);
                if (manItemForProduction == null)
                    return false;
                manItemForProduction.Saudi = saudi;
                _manItemForProductionRepository.Update(manItemForProduction);
                return await _uow.SaveChangeAsync() > 0;

            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateModelDetails(ProductionManItemDetailDto updateModelDetailDto)
        {
            try
            {
                var manItemForProduction = _manItemForProductionRepository.Get(a => a.HdrId == updateModelDetailDto.ModelID);
                if (manItemForProduction == null)
                    throw new BusinessException(StatusCodes.Status404NotFound, ErrorMessages.Error_NotFound_Order);

                manItemForProduction.FkFabricId = updateModelDetailDto.FabricID;
                manItemForProduction.FkTatreezeOprionId = updateModelDetailDto.TatreezeOptionID;
                manItemForProduction.FDesc = updateModelDetailDto.FDesc;

                // remove old manItemForProductionModelTypeDtls.
                var manItemForProductionModelTypeDtls = _manItemForProductionModelTypeDtlRepository.GetAll(x => x.FkManItemForProductionId == updateModelDetailDto.ModelID).ToList();
                _manItemForProductionModelTypeDtlRepository.DeleteRange(manItemForProductionModelTypeDtls);

                // add new manItemForProductionModelTypeDtls.
                manItemForProduction.ManItemForProductionModelTypeDtls =
                    updateModelDetailDto.ModelTypeDtls.Select(dtl => new ManItemForProductionModelTypeDtl
                    {
                        FkManItemForProductionId = updateModelDetailDto.ModelID,
                        FkModelTypeDtlId = dtl.ModelTypeDtlId
                    }).ToList();

                _manItemForProductionRepository.Update(manItemForProduction);
                return await _uow.SaveChangeAsync() > 0;
            }
            catch
            {
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Failed);
            }
        }

        public async Task<bool> AddManItem(ManItemForProductionDtlDto ManItemForProductionDtlDto)
        {
            var manItem = _mapper.Map<ManItemForProductionDtl>(ManItemForProductionDtlDto);
            await _manItemForProductionDtlRepostiory.AddAsync(manItem);
            return await _uow.SaveChangeAsync() > 0;

        }

        public async Task<bool> deleteManItem(int id)
        {
            var manItem = await _manItemForProductionDtlRepostiory.GetAsync(u => u.HdrId == id);
            _manItemForProductionDtlRepostiory.Remove(manItem);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<bool> UpdateModelCost(List<ManItemForProductionCostDto> manItemForProductionCostDtos)
        {
            try
            {
                // remove current data.
                var manItemForProductionCostEntities = _manItemProductionCostRepostiory.GetAll(m => manItemForProductionCostDtos.Select(x => x.CostId).Contains(m.CostId) &&
                                                                                                    manItemForProductionCostDtos.Select(y => y.ModelId).Contains(m.ModelId)).ToList();
                _manItemProductionCostRepostiory.DeleteRange(manItemForProductionCostEntities);

                // I have implemented new EqualityComparer to get right distinct values
                var distinctManItemForProductionCost = manItemForProductionCostDtos.Where(x => !x.IsDeleted).Distinct(new ManItemForProductionCostDtoEqualityComparer());
                var newManItemForProductionCostEntities = _mapper.Map<List<ManItemforProductionDtlCost>>(distinctManItemForProductionCost);
                await _manItemProductionCostRepostiory.AddRangeAsync(newManItemForProductionCostEntities);

                return await _uow.SaveChangeAsync() > 0;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> AddProductionCost(ManItemForProductionCostDto ManItemCostForCreatDto)
        {
            var ProductionCostEntity = _mapper.Map<ManItemforProductionDtlCost>(ManItemCostForCreatDto);
            await _manItemProductionCostRepostiory.AddAsync(ProductionCostEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> DeleteProductionCost(int id)
        {
            var costEntity = await _manItemProductionCostRepostiory.GetAsync(a => a.ModelId == id);
            if (costEntity == null)
                return false;
            _manItemProductionCostRepostiory.Remove(costEntity);
            return await _uow.SaveChangeAsync() > 0;

        }

        public async Task<bool> UpdateProductionLine(ManItemForProductionHdrupdateDto manItemForProductionHdrupdateDto)
        {
            var productionlineentity = await _manItemForProductionRepository.GetAsync(u => u.HdrId == manItemForProductionHdrupdateDto.HdrId);
            if (productionlineentity == null)
                return false;

            productionlineentity.LineId = manItemForProductionHdrupdateDto.LineId;
            await _manItemForProductionRepository.UpdateAsync(productionlineentity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<List<ManItemForProductionCostDto>> GetAllProductionCost(int modelId)
        {
            var manItemProductionCostEntity = await _manItemProductionCostRepostiory.GetAllAsync(u => u.ModelId == modelId);
            if (manItemProductionCostEntity == null)
                return null;
            var result = _mapper.Map<List<ManItemForProductionCostDto>>(manItemProductionCostEntity);
            return result;
        }

        public async Task<ManItemForProductionHdrDto> GetAllModelData(int HdrId)
        {
            var ModelhdrEntity = await _manItemForProductionRepository.GetAsync(u => u.HdrId == HdrId);
            if (ModelhdrEntity == null)
                return null;
            return _mapper.Map<ManItemForProductionHdrDto>(ModelhdrEntity);
        }

        public ProductionManItemDetailDto GetModelDetails(int modelID)
        {
            var manItemForProduction = _manItemForProductionRepository.GetAll(m => m.HdrId == modelID)
                .Include(m => m.ManItemForProductionModelTypeDtls).ThenInclude(x => x.FkModelTypeDtl).FirstOrDefault();
            if (manItemForProduction == null)
                return null;
            else
                return _mapper.Map<ProductionManItemDetailDto>(manItemForProduction);
        }
    }
}
