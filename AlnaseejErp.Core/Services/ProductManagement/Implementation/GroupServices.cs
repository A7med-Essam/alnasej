using AlnaseejErp.Core.Services.ProductManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.DTOs.ProductManagement.Group;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Implementation
{
    public class GroupServices : IGroupServices
    {
        private readonly IGroupRepository _groupRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GroupServices(IGroupRepository groupRepository, IMapper mapper, IUnitOfWork uow)
        {
            _groupRepository = groupRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<List<TblGroupTreeDto>> GetChartOfProducts()
        {
            var groupEntity = await _groupRepository.GetAllAsync(g => !g.FDeleted.Value);
            if (groupEntity == null)
                return null;
            var groupTreeList = groupEntity.Select(g => new TblGroupTreeDto()
            {
                FId = g.FId,
                FParentGroup = g.FParentGroup,
                FName = g.FId + "_" + g.FName,
                FNameA = g.FId + "_" + g.FNameA,
                FDescription = g.FDescription
            }).ToList();

            return groupTreeList;
        }

        public async Task<TblGroupDto> GetGroupById(int groupID)
        {
            try
            {
                var groupEntity = await _groupRepository.GetAsync(a => a.FId == groupID);
                if (groupEntity == null)
                    return null;
                return _mapper.Map<TblGroupDto>(groupEntity);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<TblGroupDto> CreateGroup(PostGroupDto groupDto)
        {
            try
            {
                var groupEntity = new TblGroup() {
                    FId = groupDto.FId,
                    FParentGroup = groupDto.FParentGroup,
                    FName = groupDto.FName,
                    FNameA = groupDto.FName,
                    FDescription = groupDto.FDescription,
                    FHaveSub = groupDto.IsMainGroup,
                    FHaveItems = !groupDto.IsMainGroup,
                    FRepDate = DateTime.Now,
                    UigId = 1, // currentUser.UIG_Id
                    FDeleted = false
                };
                await _groupRepository.AddAsync(groupEntity);
                var result = await _uow.SaveChangeAsync() > 0 ? _mapper.Map<TblGroupDto>(groupEntity) : null;
                return result;
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public async Task<TblGroupDto> UpdateGroup(PostGroupDto groupDto)
        {
            try
            {
                var groupEntity = await _groupRepository.GetAsync(a => a.FId == groupDto.FId);
                if (groupEntity == null)
                    return null;

                groupEntity.FParentGroup = groupDto.FParentGroup;
                groupEntity.FName = groupDto.FName;
                groupEntity.FNameA = groupDto.FNameA;
                groupEntity.FDescription = groupDto.FDescription;
                groupEntity.FHaveSub = groupDto.IsMainGroup;
                groupEntity.FHaveItems = !groupDto.IsMainGroup;

                await _groupRepository.UpdateAsync(groupEntity);
                return await _uow.SaveChangeAsync() > 0 ? _mapper.Map<TblGroupDto>(groupEntity) : null;
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> DeleteGroup(int groupID)
        {
            try
            {
                var groupEntity = await _groupRepository.GetAsync(a => a.FId == groupID);
                if (groupEntity == null)
                    return false;

                groupEntity.FDeleted = true;
                await _groupRepository.UpdateAsync(groupEntity);
                return await _uow.SaveChangeAsync() > 0;
            }
            catch(Exception ex)
            {
                return false;
            }
        }
    }
}
