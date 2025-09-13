using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.Administration;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Services.Administration.Implementation
{
    public class UserStoresServices : IUserStoresServices
    {
        private readonly IUserStoresRepository _userStoresRepository;
        private readonly ISPAdministrationRepository _administrationRepository;

        private readonly IStoreRepository _storeRepository;

        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;


        public UserStoresServices(IUserStoresRepository userStoresRepository, IMapper mapper, IUnitOfWork uow, IStoreRepository storeRepository, ISPAdministrationRepository administrationRepository)
        {


            _userStoresRepository = userStoresRepository;
            _storeRepository = storeRepository;
            _administrationRepository = administrationRepository;

            _mapper = mapper;
            _uow = uow;
        }

        public async Task<PaginationObject<Sp_UserStoresDto>> GetUserStoresByUserId(int id, int pageNum, int pageSize)
        {
            return await _administrationRepository.GetUserStoresByUserId(id, pageNum,pageSize);
        }

        public async Task<bool> UpdateUserStores(List<UserStoreDto> userStoresDtos)
        {
            try
            {
                List<UserStore> entities = new List<UserStore>();
                foreach (var itemDto in userStoresDtos)
                {
                    var item = _userStoresRepository.Get(us => us.UserId == itemDto.UserId &&
                                us.StoreId == itemDto.StoreId);
                    item.Bind = itemDto.Bind;
                    entities.Add(item);
                }
                //entities. = _mapper.Map<List<UserStore>>(userStoresDtos.Select(us => us.Bind));
                await _userStoresRepository.UpdateRangeAsync(entities);
                return await _uow.SaveChangeAsync() > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
