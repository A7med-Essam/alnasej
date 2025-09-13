using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.Administration;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using AutoMapper.Internal;

namespace AlnaseejErp.Core.Services.Administration.Implementation
{
    public class PermissionHeadServices : IPermissionHeadServices
    {

        private readonly IPermissionHeadRepository _permissionHeadRepository;
        private readonly ISPAdministrationRepository _administrationRepository;
        private readonly IGroupPermissionRepository _groupPermissionRepository;



        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public PermissionHeadServices(IPermissionHeadRepository permissionHeadRepository, IGroupPermissionRepository groupPermissionRepository, ISPAdministrationRepository administrationRepository, IMapper mapper,
            IUnitOfWork uow)
        {
            _permissionHeadRepository = permissionHeadRepository;
            _administrationRepository = administrationRepository;
            _groupPermissionRepository = groupPermissionRepository;
            _mapper = mapper;
            _uow = uow;

        }

        public async Task<List<PermissionHeadDto>> GetPermissionHead(int groupId)
        {
            //Get All Allowed PermisionIds
            var permissionHeadEntity = await _permissionHeadRepository.GetAllAsync();
            if (permissionHeadEntity == null)
                return null;

            var permissionHead = _mapper.Map<List<PermissionHeadDto>>(permissionHeadEntity.OrderBy(a => a.Headid));

            //Get Allowed PermisionIds For This User Group
            var PermissionIds = await _administrationRepository.GetPermissionIdsByGroupId(groupId);

            permissionHead = permissionHead.Where(a => PermissionIds.Any(c => c.Value == a.Headid)).ToList();
            permissionHead.ForEach(s => { s.IsChecked = true; });
            return permissionHead;
        }

        public async Task<bool> AddGroupPermissios(List<GroupPermissionDto> groupPermissionDtos)
        {
            try
            {
                var entity = _mapper.Map<List<Tblgrouppermission>>(groupPermissionDtos);
                var oldEntity =
                  await _groupPermissionRepository.GetAllAsync(a =>
                       a.Groupid == groupPermissionDtos.FirstOrDefault().Groupid);
                _groupPermissionRepository.DeleteRange(oldEntity);
                _groupPermissionRepository.AddRangeAsync(entity);

                return await _uow.SaveChangeAsync() > 0;
            }
            catch (Exception exception)
            {
                return false;
            }
        }
    }
}
