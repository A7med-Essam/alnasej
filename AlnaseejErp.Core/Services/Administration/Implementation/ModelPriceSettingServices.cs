using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Core.Repositories.Administration;
using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.DTOs.Administration;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace AlnaseejErp.Core.Services.Administration.Implementation
{
    public class ModelPriceSettingServices : IModelPriceSettingServices
    {
        private readonly IModelPriceSettingRepository _modelPriceSettingRepository;

        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public ModelPriceSettingServices(IModelPriceSettingRepository modelPriceSettingRepository,IUnitOfWork uow,IMapper mapper)
        {
            _modelPriceSettingRepository = modelPriceSettingRepository;
            _uow = uow;
            _mapper = mapper;

        }
        public async Task<PaginationObject<ModelPriceSettingDto>> GetAllModelPriceSetting(int pageNum, int pageSize)
        {
            var res =( await _modelPriceSettingRepository.GetAllAsync())
                .OrderByDescending(a => a.Id)
                .ProjectTo<ModelPriceSettingDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);
        }

        public async Task<ModelPriceSettingDto> GetById(int id)
        {
            try
            {
                var modelPriceSettingEntity = await _modelPriceSettingRepository.GetAsync(a => a.Id == id );
                if (modelPriceSettingEntity == null)
                    return null;
                return _mapper.Map<ModelPriceSettingDto>(modelPriceSettingEntity);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> UpdateModelPriceSetting(ModelPriceSettingDto modelPriceSettingDto)
        {
            var ModelPriceSettingEntity = await _modelPriceSettingRepository.GetAsync(a => a.Id == modelPriceSettingDto.Id);
            if (ModelPriceSettingEntity == null)
                return false;
            ModelPriceSettingEntity = _mapper.Map<ModelPriceSetting>(modelPriceSettingDto);
            await _modelPriceSettingRepository.UpdateAsync(ModelPriceSettingEntity);
            return await _uow.SaveChangeAsync() > 0;
        }
    }
}
