using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs;

namespace AlnaseejErp.Core.Services.AuthService.Abstraction
{
    public interface IAuthService
    {
        Task<(bool, string)> Login(LoginDto loginDto);

    }
}
