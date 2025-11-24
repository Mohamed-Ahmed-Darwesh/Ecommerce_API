using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Shared.DTOs.IdentityDTOs
{
    public record RegisterDTO(string UserName,string DisplayName, [EmailAddress]string Email, string Password,[Phone] string PhoneNumber);

}
