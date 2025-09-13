using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.DTOs.Administration.UserPrivileges;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.Administration.Implementation
{
    public class UserPrivilegeServices : IUserPrivilegeServices
    {
        private readonly ISPAdministrationRepository _administrationRepository;
        private readonly IUserPrivilegeRepository _userPrivilegeRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public UserPrivilegeServices(IUserPrivilegeRepository userPrivilegeRepository, IMapper mapper, IUnitOfWork uow, ISPAdministrationRepository administrationRepository)
        {
            _administrationRepository = administrationRepository;
            _userPrivilegeRepository = userPrivilegeRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<bool> UpdateUserPrivilege(List<UserPrivilegeDto> userPrivilegeDtos)
        {
            var userPrivililegeEntity = _mapper.Map<List<UserPrivilege>>(userPrivilegeDtos);
            await _userPrivilegeRepository.UpdateRangeAsync(userPrivililegeEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public PaginationObject<Sp_UserPrivilegeDto> GetByUserId(int UserID, int pageId, int take)
        {
            return _administrationRepository.GetUserPrivilegesByUserId(UserID,pageId,take);
        }

        public Sp_UserPrivilegePageDto GetByPageID(int UserID, int pageId)
        {
            return _administrationRepository.GetUserPrivilegesByUserIdAndPageID(UserID, pageId);
        }
    }
}
