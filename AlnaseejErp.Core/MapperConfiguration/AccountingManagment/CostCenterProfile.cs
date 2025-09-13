using AlnaseejErp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.AccountingManagement;
namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void CostCenterProfile()
        {
            CreateMap<CostCenter, CostCenterDto>().ReverseMap();
            CreateMap<CostCenter, CostCenterTreeDto>();
        }
    }
}
