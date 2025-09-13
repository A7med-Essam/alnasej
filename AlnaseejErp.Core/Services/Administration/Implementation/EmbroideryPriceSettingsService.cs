using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using AlnaseejErp.Domain.DTOs.SP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.Services.Administration.Implementation
{
    public class EmbroideryPriceSettingsService : IEmbroideryPriceSettingsService
    {
        private readonly IRepository<EmbroideryPriceSettingsDto> _EmbroideryPriceRepository;
        private readonly ISPAdministrationRepository _sPAdministrationRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public EmbroideryPriceSettingsService(
           IRepository<EmbroideryPriceSettingsDto> embroideryPriceRepository,
           ISPAdministrationRepository sPAdministrationRepository,
           IMapper mapper,
           IUnitOfWork uow)
        {
            _EmbroideryPriceRepository = embroideryPriceRepository;
            _sPAdministrationRepository = sPAdministrationRepository;
            _mapper = mapper;
            _uow = uow;
        }

        #region Hussein

        public async Task<PaginationObject<EmbroideryPriceSettingsDto>> SelectAll(int pageNum, int pagSize)
        {
            int Skip = (pageNum - 1) * pagSize;
            object[] parameters = { };
            var lstEmbroideryPriceSettingsDtos = await _EmbroideryPriceRepository.FromSql("SP_EmbroideryPriceSettings_SelectAll", parameters);
            if (lstEmbroideryPriceSettingsDtos == null)
            {
                return null;
            }
            return Shared.Helpers.PaginationHelper.Create(lstEmbroideryPriceSettingsDtos.AsQueryable(), pageNum, pagSize);
        }
        public async Task< PaginationObject<EmbroideryPriceSettingsDto>> SelectMultipleByPK(string ID ,int pageNum, int pagSize)
        {
            return await _sPAdministrationRepository.EmbroideryPriceSittingSelectMultipleByPK(ID, pageNum,  pagSize);

        }
        public async Task<EmbroideryPriceSettingsDto> SelectByPK(int Id)
        {
                return await  _sPAdministrationRepository.EmbroideryPriceSittingSelectByPK(Id);

        }
       
        public async Task<bool> Delete(int id)
        {
            //this methos Sets quantity with 0
            return await    _sPAdministrationRepository.EmbroideryPriceSittingDelete(id);
        }
        public async Task<bool> Update(EmbroideryPriceSettingsDto objEmbroideryPriceSettingsDto)
        {
            return await _sPAdministrationRepository.EmbroideryPriceSittingUpdate(objEmbroideryPriceSettingsDto);

        }
        public async Task<bool> Insert(EmbroideryPriceSettingsDto objEmbroideryPriceSettingsDto)
        {
            return await _sPAdministrationRepository.EmbroideryPriceSittingInsert(objEmbroideryPriceSettingsDto);
        }



        #endregion 



    }
}
