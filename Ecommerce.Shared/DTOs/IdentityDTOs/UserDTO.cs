using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Shared.DTOs.IdentityDTOs
{
    public record UserDTO(string UserName, string Email, string Token);

}
