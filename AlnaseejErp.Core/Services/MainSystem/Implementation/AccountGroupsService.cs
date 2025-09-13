using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem.AccountGroups;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.MainSystem.Implementation
{
    public class AccountGroupsService : IAccountGroupsServices
    {
        private readonly IAccountGroupsRepository _accountGroupsRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public AccountGroupsService(IAccountGroupsRepository AccountGroupsRepository, IUnitOfWork uow, IMapper mapper)
        {
            _accountGroupsRepository = AccountGroupsRepository;
            _uow = uow;
            _mapper = mapper;
        }
        public async Task<bool> CreateAccountGroup(AccountGroupsDto accountGroupsDto)
        {
            var accountGroupEntity = _mapper.Map<AccountGroup>(accountGroupsDto);
            await _accountGroupsRepository.AddAsync(accountGroupEntity);
            return await _uow.SaveChangeAsync() > 0;

            
        }

        public async Task<bool> DeleteAccountGroup(int Id)
        {
            try
            {
                var accGrops = await _accountGroupsRepository.GetAsync(a => a.Id == Id);
                if (accGrops == null)
                    return false;
                accGrops.IsDeleted = true;
                await _accountGroupsRepository.UpdateAsync(accGrops);
                return await _uow.SaveChangeAsync() > 0;

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<AccountGroupsDto> GetAccountGroupById(int Id)
        {
            var accGropsEntity = await _accountGroupsRepository.GetIncludesAsync(a => a.Id == Id && !a.IsDeleted);
            if (accGropsEntity == null)
                return null;
            return _mapper.Map<AccountGroupsDto>(accGropsEntity);
        }

        public async Task<PaginationObject<AccountGroupsDto>> GetAllAccountGroups(int pageNum, int pagSize)
        {
            int Skip = (pageNum - 1) * pagSize;
            var accountGroupsEntity = await _accountGroupsRepository.GetAllAsync();
            accountGroupsEntity = accountGroupsEntity.Skip(Skip).Take(pagSize);
            if (accountGroupsEntity == null)
                return null;

            var accGroupsList = _mapper.Map<List<AccountGroupsDto>>(accountGroupsEntity.OrderByDescending(a => a.ArabicName).ToList());
            return new PaginationObject<AccountGroupsDto>(accGroupsList, accGroupsList.Count, pageNum, pageNum);
        }

        public async Task<bool> UpdateAccountGroup(AccountGroupsDto accGDto)
        {
            var accGroupsEntity = await _accountGroupsRepository.GetAsync(a => a.Id == accGDto.Id && !a.IsDeleted);
            if (accGroupsEntity == null)
                return false;
            accGroupsEntity = _mapper.Map<AccountGroup>(accGDto);
            await _accountGroupsRepository.UpdateAsync(accGroupsEntity);
            return await _uow.SaveChangeAsync() > 0;
        }
    }
}
