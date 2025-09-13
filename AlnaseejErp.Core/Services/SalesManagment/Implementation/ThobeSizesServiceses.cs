using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AutoMapper.QueryableExtensions;

namespace AlnaseejErp.Core.Services.SalesManagement.Implementation
{
    public class ThobeSizesServiceses : IThobeSizesServices
    {
        private readonly IThobeSizesRepository _thobeSizesRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public ThobeSizesServiceses(IThobeSizesRepository thobeSizesRepository, IMapper mapper, IUnitOfWork uow)
        {
            _thobeSizesRepository = thobeSizesRepository;
            _mapper = mapper;
            _uow = uow;
        }

        

        public async Task<PaginationObject<ThobeSizeDto>> GetAllThobeSizes(int pageNum, int pageSize)
        {
            var ThobeSizesList = (await _thobeSizesRepository.GetAllAsync(u => u.Active && !u.IsDeleted))
                .OrderByDescending(a => a.Id)
                .ProjectTo<ThobeSizeDto>(_mapper.ConfigurationProvider)
                ;
            
            return Shared.Helpers.PaginationHelper.Create(ThobeSizesList, pageNum, pageSize); ;
        }

        public async Task<ThobeSizeDto> GetThobeSizeByID(int id)
        {
            var ThobesizeEntity = await _thobeSizesRepository.GetAsync(u => u.Id == id && !u.IsDeleted && u.Active);
            if (ThobesizeEntity == null)
                return null;
            return _mapper.Map<ThobeSizeDto>(ThobesizeEntity);
        }

        public async Task<bool> UpdateThobeSizes(ThobeSizeDto thobeSizeDto)
        {
            var ThobeSizesEntity = await _thobeSizesRepository.GetAsync(u => u.Id == thobeSizeDto.Id);
            if (ThobeSizesEntity == null)
                return false;

            var thobe = _mapper.Map(thobeSizeDto, ThobeSizesEntity);
            await _thobeSizesRepository.UpdateAsync(thobe);
            return await _uow.SaveChangeAsync() > 0;
        }

        
    }
}
