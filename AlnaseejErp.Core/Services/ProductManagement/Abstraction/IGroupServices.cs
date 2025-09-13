using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.DTOs.ProductManagement.Group;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Abstraction
{
    public interface IGroupServices
    {
        Task<List<TblGroupTreeDto>> GetChartOfProducts();
        Task<TblGroupDto> GetGroupById(int groupID);
        Task<TblGroupDto> CreateGroup(PostGroupDto groupDto);
        Task<TblGroupDto> UpdateGroup(PostGroupDto groupDto);
        Task<bool> DeleteGroup(int groupID);
    }
}
