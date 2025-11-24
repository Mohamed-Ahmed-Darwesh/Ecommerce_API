using Ecommerce.Shared.CommonExceptions;
using Ecommerce.Shared.DTOs.IdentityDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.ServicesAbstraction.Services
{
    public interface IAuthenticationService
    {
        Task<Result<UserDTO>>  LoginAsync(LoginDTO loginDTO);
        Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO);
        Task<Result<UserDTO>> FindUserByEmail (string userEmail);
        Task<bool> CheckEmailAsync(string email);
    }
}
