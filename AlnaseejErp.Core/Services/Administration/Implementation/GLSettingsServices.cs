using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.DTOs;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.Administration.Implementation
{
   public  class GLSettingsServices: IGLSettingsServices
    {
        private readonly IGLSettingsRepository _gLSettingsRepository;
        private readonly IMapper _mapper;
        public GLSettingsServices( IGLSettingsRepository gLSettingsRepository,IMapper mapper )
        {
            _gLSettingsRepository = gLSettingsRepository;
            _mapper = mapper;
        }

        public async Task<GLSettingsDto> GetGLSettings(int Id)
        {
            var gLSettingsEntity =await _gLSettingsRepository.GetAsync(gls => gls.Id == Id);
            if (gLSettingsEntity == null)
                return null;
            return _mapper.Map<GLSettingsDto>(gLSettingsEntity);

        }
    }
}
