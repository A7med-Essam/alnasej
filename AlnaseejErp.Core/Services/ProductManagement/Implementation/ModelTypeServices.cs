using AlnaseejErp.Core.Services.ProductManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Implementation
{
    public class ModelTypeServices : IModelTypeServices
    {
        private readonly IModelTypeRepository _ModelTypeRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public ModelTypeServices(IModelTypeRepository modelTypeRepository, IMapper mapper, IUnitOfWork uow)
        {
            _ModelTypeRepository = modelTypeRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<PaginationObject<TblModelTypeDto>> GetModelType(int pageNum, int pagSize)
        {
            int Skip = (pageNum - 1) * pagSize;
            var ModeltypeEntity =( await _ModelTypeRepository.GetAllAsync(a => a.IsDeleted == false && a.IsActive== true))
                .OrderByDescending(x=>x.Id).ProjectTo<TblModelTypeDto>(_mapper.ConfigurationProvider)
                ;
            return Shared.Helpers.PaginationHelper.Create(ModeltypeEntity, pageNum, pagSize);
        }

        public async Task<TblModelTypeDto> GetModelTypeById(int ID)
        {
            try
            {
                var modeltypeEntity = await _ModelTypeRepository.GetAsync(a => a.Id == ID);
                if (modeltypeEntity == null)
                    return null;
                return _mapper.Map<TblModelTypeDto>(modeltypeEntity);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> CreateModelType(TblModelTypeDto TblModelTypeDto)
        {
            var ModeltypeEntity = _mapper.Map<TblModelType>(TblModelTypeDto);
            await _ModelTypeRepository.AddAsync(ModeltypeEntity); 
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<bool> UpdateModelType(TblModelTypeDto TblModelTypeDto)
        {
            var modeltypeEntity = await _ModelTypeRepository.GetAsync(a => a.Id == TblModelTypeDto.Id);
            if (modeltypeEntity == null)
                return false;
            modeltypeEntity = _mapper.Map<TblModelType>(TblModelTypeDto);
            await _ModelTypeRepository.UpdateAsync(modeltypeEntity);
            return await _uow.SaveChangeAsync() > 0;
        }
        public async Task<bool> DeleteModelType(int ID)
        {
            var ModelTypeEntity = await _ModelTypeRepository.GetAsync(a => a.Id == ID);
            if (ModelTypeEntity == null)
                return false;
            ModelTypeEntity.IsDeleted = true;
            await _ModelTypeRepository.UpdateAsync(ModelTypeEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public IEnumerable<ModelTypelDto> GetList()
        {
            var res = _ModelTypeRepository.GetListIncluding(x => x.TblModelTypeDetails,x=>true).ProjectTo<ModelTypelDto>(_mapper.ConfigurationProvider);
            return res;
        }
        
       
    }
}
