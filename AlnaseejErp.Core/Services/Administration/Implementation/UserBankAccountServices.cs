using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.DTOs.Administration.UserBankAccounts;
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

namespace AlnaseejErp.Core.Services.Administration.Implementation
{
    public class UserBankAccountServices : IUserBankAccountServices
    {
        private readonly IUserBankAccountRepository _userBankAccountRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;

        public UserBankAccountServices(IUserBankAccountRepository userBankAccountRepository, IMapper mapper, IUnitOfWork uow)
        {
            _userBankAccountRepository = userBankAccountRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<PaginationObject<UserBankAccountDto>> GetAll(int pageNum, int pageSize)
        {
            try
            {
                var userBankAccountEntity = (await _userBankAccountRepository.GetAllAsync())
                    .OrderByDescending(x=>x.FId)
                    .ProjectTo<UserBankAccountDto>(_mapper.ConfigurationProvider);
                return Shared.Helpers.PaginationHelper.Create(userBankAccountEntity, pageNum, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<PaginationObject<UserBankAccountDto>> GetByUserId(int userID , int pageNum, int pageSize)
        {
            try
            {
                var userBankAccountEntity = (await _userBankAccountRepository.GetAllAsync(a => a.UserId == userID))
                       .OrderByDescending(x => x.FId)
                       .ProjectTo<UserBankAccountDto>(_mapper.ConfigurationProvider);
                return Shared.Helpers.PaginationHelper.Create(userBankAccountEntity, pageNum, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> SaveUserBankAccount(List<UserBankAccountDto> userBankAccountCollection)
        {
            // 1- remove user bank account by user id.
            int userID = userBankAccountCollection.Count > 0 ? userBankAccountCollection[0].UserId : 0;
            var userBankAccountList = _userBankAccountRepository.GetAll(x => x.UserId == userID);
            _userBankAccountRepository.DeleteRange(userBankAccountList);

            // 2- add user bank accounts as new.
            UserBankAccount userBankAccountEntity = null;
            foreach (var userBankAccountDto in userBankAccountCollection)
            {
                userBankAccountEntity = _mapper.Map<UserBankAccount>(userBankAccountDto);
                await _userBankAccountRepository.AddAsync(userBankAccountEntity);
            }

            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }
    }
}
