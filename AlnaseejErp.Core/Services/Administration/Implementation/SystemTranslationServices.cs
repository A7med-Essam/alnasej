
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.DTOs.Administration.TblPagesFields;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.Entities;

using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using Microsoft.AspNetCore.Http;

namespace AlnaseejErp.Core.Services.Administration.Implementation
{
    public class SystemTranslationServices : ISystemTranslationServices
    {
        private readonly ISPAdministrationRepository _administrationRepository;
        private readonly ITblPagesFieldRepository _pagesFieldRepository;

        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public SystemTranslationServices(ISPAdministrationRepository administrationRepository, ITblPagesFieldRepository pagesFieldRepository, IMapper mapper, IUnitOfWork uow)
        {
            _administrationRepository = administrationRepository;
            _pagesFieldRepository = pagesFieldRepository;
            _mapper = mapper;
            _uow = uow;

        }

        public async Task<TblPagesFieldsDto> GetPagesFieldById(int id)
        {
            try
            {
                var PagesField = await _pagesFieldRepository.GetAsync(a => a.Id == id);
                if (PagesField == null)
                    return null;
                return _mapper.Map<TblPagesFieldsDto>(PagesField);
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<PagesFieldsDto>> GetListPagesFieldByLabelNameCode( List<string> Codes)
        {
            try
            {
                var PagesField = await _pagesFieldRepository.GetAllAsync(a=>Codes.Contains(a.Radlabelnamecode));
                if (PagesField == null)
                    return null;
                return _mapper.Map<List<PagesFieldsDto>>(PagesField);
            }
            catch
            {
                return null;
            }
        }

        public async Task<PaginationObject<Sp_Tblpagesfield_SelectDto>> GetTblPagesField(TblPagesFieldsDto pagesFieldsDto, int pageId, int take)
        {
            return await _administrationRepository.GetTblPagesField(pagesFieldsDto, pageId, take);
        }

        public async Task<bool> UpdatePagesField(TblPagesFieldsDto pagesFieldsDto)
        {
            var PagesFieldEntity = await _pagesFieldRepository.GetAsync(a => a.Id == pagesFieldsDto.Id);
            if (PagesFieldEntity == null)
                return false;
            PagesFieldEntity = _mapper.Map<Tblpagesfield>(pagesFieldsDto);
            await _pagesFieldRepository.UpdateAsync(PagesFieldEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> CreatePagesField(TblPagesFieldsDto pagesFieldsDto)
        {
            try
            {
                Tblpagesfield pagesFieldEntity = _mapper.Map<Tblpagesfield>(pagesFieldsDto);
                await _pagesFieldRepository.AddAsync(pagesFieldEntity);
                var result = await _uow.SaveChangeAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                if (ex is BusinessException businessException)
                    throw;
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Failed);
            }
        }
    }
}

