using AlnaseejErp.Core.Services.AccountingManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.Implementation
{
    public class AccountGroupService : IAccountGroupService
    {

        #region constractor
        private readonly IAccountGroupRepository _accountGroupRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        public AccountGroupService(
           IAccountGroupRepository accountGroupRepository,
            IMapper mapper,
            IUnitOfWork uow

            )
        {
            _accountGroupRepository = accountGroupRepository;
            _mapper = mapper;
            _uow = uow;
        }


        #endregion
        public async Task<bool> Delete(int id)
        {
            var entity = await _accountGroupRepository.GetAsync(a => a.Id == id);
            if (entity == null)
                return false;

            entity.IsDeleted = true;
            await _accountGroupRepository.UpdateAsync(entity);

            var result = await _uow.SaveChangeAsync();
            return result > 0;

        }

        public async Task<PaginationObject<AccountGroupDto>> Getlist(int pageNum, int pagSize)
        {
            var skip = (pageNum - 1) * pagSize;
            var accountGroupsList = await _accountGroupRepository.GetAllAsync(a => !a.IsDeleted);
            var accountGroupPage = accountGroupsList.Skip(skip).Take(pagSize).ToList();
            var count = accountGroupsList.Count();
            int totalPage = count / pagSize;
            if (totalPage % pagSize > 0)
            {
                totalPage++;
            }
            var result = new PaginationObject<AccountGroupDto>(
                _mapper.Map<List<AccountGroupDto>>(accountGroupPage),
              count, pageNum, totalPage
                );
            return result;

        }

        public async Task<bool> Insert(AccountGroupDto objAccountGroup)
        {
            var entity = _mapper.Map<AccountGroup>(objAccountGroup);
            await _accountGroupRepository.AddAsync(entity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> Update(AccountGroupDto objAccountGroup)
        {
            var entity = _mapper.Map<AccountGroup>(objAccountGroup);
            await _accountGroupRepository.UpdateAsync(entity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<AccountGroupDto> SelectByPK(int Id)
        {
            var entity = await _accountGroupRepository.GetAsync(a => a.Id == Id);
            var result = _mapper.Map<AccountGroupDto>(entity);
            return result;
        }
    }
}
