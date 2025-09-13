using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.DTOs.Administration.UserGroups;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using Microsoft.Extensions.Logging;
using AutoMapper.QueryableExtensions;

namespace AlnaseejErp.Core.Services.Administration.Implementation
{
    public class UserGroupsServices : IUserGroupsServices
    {
        private readonly IUserGroupsRepository _userGroupsRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;


        public UserGroupsServices(IUserGroupsRepository groupRepository, IMapper mapper, IUnitOfWork uow)
        {


            _userGroupsRepository = groupRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public  async Task<bool> CreateGroup(TblGrouphdrDto grouphdrDto)
        {
            var groupEntity = _mapper.Map<Tblgrouphdr>(grouphdrDto);
            await _userGroupsRepository.AddAsync(groupEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;

        }

        public async Task<bool> DeleteGroup(int id)
        {
            var groupEntity = await _userGroupsRepository.GetAsync(a => a.Groupid == id);
            groupEntity.IsDeleted = true;
             await _userGroupsRepository.UpdateAsync(groupEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<PaginationObject<TblGrouphdrDto>> GetAll(int pageNum = 1, int pageSize = 10)
        {
            try
            {
                var groupEntity = (await _userGroupsRepository.GetAllAsync( a=> !a.IsDeleted))
                    .OrderByDescending(a => a.Groupid)
                    .ProjectTo<TblGrouphdrDto>(_mapper.ConfigurationProvider);
               return Shared.Helpers.PaginationHelper.Create(groupEntity, pageNum, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<TblGrouphdrDto> GetById(long groupId)
        {
            try
            {
                var groupEntity = await _userGroupsRepository.GetAsync(a => a.Groupid == groupId  &&!a.IsDeleted);
                if (groupEntity == null)
                    return null;
                return _mapper.Map<TblGrouphdrDto>(groupEntity);
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public async Task<bool> UpdateGroup(TblGrouphdrDto groupDto)
        {
            var groupEntity = await _userGroupsRepository.GetAsync(a => a.Groupid == groupDto.Groupid &&  !a.IsDeleted);
            if (groupEntity == null)
                return false;
            groupEntity = _mapper.Map<Tblgrouphdr>(groupDto);
            await _userGroupsRepository.UpdateAsync(groupEntity);
            return await _uow.SaveChangeAsync() > 0;
        }
    }
}
