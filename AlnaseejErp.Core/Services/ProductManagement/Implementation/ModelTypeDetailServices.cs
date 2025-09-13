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
    public class ModelTypeDetailServices : IModelTypeDetailServices
    {
        private readonly IModelTypeDetailRepository _modelTypeDetailRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public ModelTypeDetailServices(IModelTypeDetailRepository modelTypeDetailRepository, IMapper mapper, IUnitOfWork uow)
        {
            _modelTypeDetailRepository = modelTypeDetailRepository;
            _mapper = mapper;
            _uow = uow;
        }


        public async Task<PaginationObject<TblModelTypeDetailDto>> GetModelTypeDtl(int pageNum, int pagSize,int modeltypeid)
        {
            int Skip = (pageNum - 1) * pagSize;
            var ModeltypeDtlEntity = (await _modelTypeDetailRepository.GetAllAsync(a => !a.IsDeleted.Value && a.IsActive.Value  && a.ModelTypeId == modeltypeid))
                .OrderByDescending(x=>x.Id).ProjectTo< TblModelTypeDetailDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(ModeltypeDtlEntity, pageNum, pagSize);

        }

        public async Task<TblModelTypeDetailDto> GetModelTypeDtlById(int id)
        {
            try
            {
                var modeltypeDtlEntity = await _modelTypeDetailRepository.GetAsync(a => a.Id == id && !a.IsDeleted.Value && a.IsActive.Value);
                if (modeltypeDtlEntity == null)
                    return null;
                return _mapper.Map<TblModelTypeDetailDto>(modeltypeDtlEntity);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> CreateModelTypeDtl(TblModelTypeDetailForCreatDto TblModelTypeDetailDto)
        {
            var ModeltypeDtlEntity = _mapper.Map<TblModelTypeDetail>(TblModelTypeDetailDto);
            var serial =  _modelTypeDetailRepository.GetList(x =>true).Max(x => x.Serial) + 1;
            ModeltypeDtlEntity.Serial = serial;
            var x = await _modelTypeDetailRepository.AddAsync(ModeltypeDtlEntity);

            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<bool> UpdateModelTypeDtl(TblModelTypeDetailForCreatDto TblModelTypeDetailDto)
        {
            var modeltypeDtlEntity = await _modelTypeDetailRepository.GetAsync(a => a.Id == TblModelTypeDetailDto.Id);
            if (modeltypeDtlEntity == null)
                return false;
            modeltypeDtlEntity = _mapper.Map<TblModelTypeDetail>(TblModelTypeDetailDto);
            await _modelTypeDetailRepository.UpdateAsync(modeltypeDtlEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<bool> DeleteModelTypeDtl(int ID)
        {
            var ModelTypeDtlEntity = await _modelTypeDetailRepository.GetAsync(a => a.Id == ID);
            if (ModelTypeDtlEntity == null)
                return false;
            ModelTypeDtlEntity.IsDeleted = true;
            await _modelTypeDetailRepository.UpdateAsync(ModelTypeDtlEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

       
    }
}
