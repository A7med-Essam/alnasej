using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.DTOs.Administration.UserCashes;
using AlnaseejErp.Domain.DTOs.Administration.UserCashFields;
using AlnaseejErp.Domain.DTOs.SP;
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
    public class UserCashServices : IUserCashServices
    {
        private readonly ISPAdministrationRepository _administrationRepository;
        private readonly IUserCashRepository _userCashRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;

        public UserCashServices(ISPAdministrationRepository administrationRepository, IUserCashRepository userCashRepository, IMapper mapper, IUnitOfWork uow)
        {
            _administrationRepository = administrationRepository;
            _userCashRepository = userCashRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<PaginationObject<UserCashDto>> GetAllUserCash(int pageNum = 1, int pageSize = 10)
        {
            try
            {
                var res = (await _userCashRepository.GetAllAsync())
                    .OrderByDescending(x=>x.FId)
                    .ProjectTo<UserCashDto>(_mapper.ConfigurationProvider);
                return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize); 
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public PaginationObject<Sp_UserCashDto> GetUserCashByUserId(int UserID, int pageNum = 1, int pageSize = 10)
        {
            try
            {
                var res =  _administrationRepository.GetUserCashByUserId(UserID);
                return Shared.Helpers.PaginationHelper.Create(res.AsQueryable(), pageNum, pageSize); 
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> SaveUserCash(List<UserCashDto> userCashCollection)
        {
            // 1- remove user cash by user id.
            int userID = userCashCollection.Count > 0 ? userCashCollection[0].UserId : 0;
            var userCashList = _userCashRepository.GetAll(x => x.UserId == userID);
            _userCashRepository.DeleteRange(userCashList);

            // 2- add user cashes as new.
            UserCash userCashEntity = null;
            foreach (var userCashDto in userCashCollection)
            {
                userCashEntity = _mapper.Map<UserCash>(userCashDto);
                await _userCashRepository.AddAsync(userCashEntity);
            }

            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }
    }
}
