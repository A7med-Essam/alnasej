using AlnaseejErp.Core.Services.InventoryManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.DTOs.InventoryManagement.WithdrawTypes;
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

namespace AlnaseejErp.Core.Services.InventoryManagement.Implementation
{
    public class WithdrawTypeServices : IWithdrawTypeServices
    {
        private readonly IWithdrawTypeRepository _withdrawTypeRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public WithdrawTypeServices(IWithdrawTypeRepository withdrawTypeRepository, IUnitOfWork uow, IMapper mapper)
        {
            _withdrawTypeRepository = withdrawTypeRepository;
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<PaginationObject<WithdrawTypeDto>> GetAllWithdrawTypes(int pageNum, int pagSize)
        {
            int Skip = (pageNum - 1) * pagSize;
            var withdrawTypeEntity = (await _withdrawTypeRepository.GetAllAsync(w => !w.IsDeleted))
                .OrderByDescending(x => x.Id).ProjectTo<WithdrawTypeDto>(_mapper.ConfigurationProvider);

            return Shared.Helpers.PaginationHelper.Create(withdrawTypeEntity, pageNum, pagSize);
        }

        public async Task<WithdrawTypeDto> GetWithdrawTypeById(int withdrawTypeID)
        {
            var withdrawTypeEntity = await _withdrawTypeRepository.GetAsync(w => w.Id == withdrawTypeID && !w.IsDeleted);
            if (withdrawTypeEntity == null)
                return null;

            return _mapper.Map<WithdrawTypeDto>(withdrawTypeEntity);
        }

        public async Task<bool> CreateWithdrawType(WithdrawTypeDto withdrawTypeDto)
        {
            var withdrawTypeEntity = _mapper.Map<WithdrawType>(withdrawTypeDto);
            await _withdrawTypeRepository.AddAsync(withdrawTypeEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<bool> UpdateWithdrawType(WithdrawTypeDto withdrawTypeDto)
        {
            var withdrawTypeEntity = await _withdrawTypeRepository.GetAsync(w => w.Id == withdrawTypeDto.Id && !w.IsDeleted);
            if (withdrawTypeEntity == null)
                return false;

            withdrawTypeEntity = _mapper.Map<WithdrawType>(withdrawTypeDto);
            await _withdrawTypeRepository.UpdateAsync(withdrawTypeEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<bool> DeleteWithdrawType(int withdrawTypeID)
        {
            var withdrawTypeEntity = await _withdrawTypeRepository.GetAsync(w => w.Id == withdrawTypeID);
            if (withdrawTypeEntity == null)
                return false;

            withdrawTypeEntity.IsDeleted = true;
            await _withdrawTypeRepository.UpdateAsync(withdrawTypeEntity);
            return await _uow.SaveChangeAsync() > 0;
        }
    }
}
