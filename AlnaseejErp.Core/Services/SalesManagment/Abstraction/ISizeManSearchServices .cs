
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Shared.DTOs;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.SalesManagment.Abstraction
{
    public interface ISizeManSearchServices
    {
        Task<SizeManSearchDto> GetsearchDataHeaderById(int id);

    }
}
