using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem;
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

namespace AlnaseejErp.Core.Services.MainSystem.Implementation
{
    public class UserItemGroupServices : IUserItemGroupServices
    {
        private readonly IUserItemGroupRepository _userItemGroupRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public UserItemGroupServices(IUserItemGroupRepository userItemGroupRepository, IUnitOfWork uow, IMapper mapper)
        {
            _userItemGroupRepository = userItemGroupRepository;
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<PaginationObject<UserItemGroupDto>> GetAllUserItemGroups(int pageNum, int pagSize)
        {
            var userItemGroupEntity =( await _userItemGroupRepository.GetAllAsync(u => !u.IsDeleted))
                .OrderByDescending(a => a.UigId)
                .ProjectTo<UserItemGroupDto>(_mapper.ConfigurationProvider);
            return  Shared.Helpers.PaginationHelper.Create(userItemGroupEntity, pageNum, pagSize);
        }

        public async Task<UserItemGroupDto> GetUserItemGroupById(int uIGID)
        {
            var userItemGroupEntity = await _userItemGroupRepository.GetAsync(u => u.UigId == uIGID && !u.IsDeleted);
            if (userItemGroupEntity == null)
                return null;

            return _mapper.Map<UserItemGroupDto>(userItemGroupEntity);
        }

        public async Task<bool> CreateUserItemGroup(UserItemGroupDto userItemGroupDto)
        {
            var supplierEntity = _mapper.Map<Useritemgroup>(userItemGroupDto);
            await _userItemGroupRepository.AddAsync(supplierEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<bool> UpdateUserItemGroup(UserItemGroupDto userItemGroupDto)
        {
            var userItemGroupEntity = await _userItemGroupRepository.GetAsync(u => u.UigId == userItemGroupDto.UigId && !u.IsDeleted);
            if (userItemGroupEntity == null)
                return false;

            userItemGroupEntity = _mapper.Map<Useritemgroup>(userItemGroupDto);
            await _userItemGroupRepository.UpdateAsync(userItemGroupEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<bool> DeleteUserItemGroup(int uIGID)
        {
            var userItemGroupEntity = await _userItemGroupRepository.GetAsync(u => u.UigId == uIGID && !u.IsDeleted);
            userItemGroupEntity.IsDeleted = true;
            await _userItemGroupRepository.UpdateAsync(userItemGroupEntity);
            return await _uow.SaveChangeAsync() > 0;
        }
    }
}
