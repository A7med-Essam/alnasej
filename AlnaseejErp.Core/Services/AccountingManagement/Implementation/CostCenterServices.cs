using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.Implementation
{
    public class CostCenterServices : ICostCenterServices
    {


        #region constractor
        private readonly ICostCenterRepository _costCenterstRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        public CostCenterServices(
           ICostCenterRepository costCenterstRepository,
            IMapper mapper,
            IUnitOfWork uow

            )
        {
            _costCenterstRepository = costCenterstRepository;
            _mapper = mapper;
            _uow = uow;
        }
        #endregion
        public async Task<bool> Delete(long id)
        {
            var entity = await _costCenterstRepository.GetAsync(a => a.Id == id);
            if (entity == null)
                return false;
            entity.IsDeleted = true;
            await _costCenterstRepository.UpdateAsync(entity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;

        }

        public async Task<CostCenterDto> GetCostCenter(long Id)
        {
            var entity = await _costCenterstRepository.GetAsync(a => a.Id == Id);

            var result = _mapper.Map<CostCenterDto>(entity);
            return result;
        }

        public async Task<long> GetIdByParentId(long parentId, int digit)
        {
            var l = await _costCenterstRepository.GetAllAsync(a => a.ParentId == parentId);
            var maxid = l.Any() ? l.Max(a => a.Id) : 0;
            if (maxid == 0)
            {

                var one = "1";

                maxid = long.Parse(parentId.ToString() + one.ToString().PadLeft(digit, '0'));


            }
            else
                maxid += 1;

            return maxid;

        }

        public async Task<bool> Insert(CostCenterDto objCostCenter)
        {

            var entity = _mapper.Map<CostCenter>(objCostCenter);
            await _costCenterstRepository.AddAsync(entity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;

        }

        public async Task<CostCenterDto> SelectByPK(long Id)
        {
            var entity = await _costCenterstRepository.GetAsync(a => a.Id == Id);
            var result = _mapper.Map<CostCenterDto>(entity);
            return result;
        }

        public async Task<List<CommonTreeDataDto>> SelectCostCenterTree(AlnaseejErp.Shared.Enum.Language lang)
        {
            var listOfCostCenter = await _costCenterstRepository.GetAllAsync(a=>a.IsDeleted==false);
            var result =listOfCostCenter.Select(a=>
                                  new CommonTreeDataDto { 
                                          ID = a.Id, 
                                          ParentID = a.ParentId, 
                                          Name = lang == Shared.Enum.Language.Ar ? a.ArabicName : a.EnglishName });
            return result.ToList();
        }

        public async Task<bool> Update(CostCenterDto objCostCenter)
        {
          
            var entity = _mapper.Map<CostCenter>(objCostCenter);
            await _costCenterstRepository.UpdateAsync(entity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

    
    }
}
