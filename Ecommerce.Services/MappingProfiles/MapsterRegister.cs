using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services.MappingProfiles
{
    public static class MapsterRegister
    {

        public static void RegisterMappings(string? baseUrl)
        {
            ProductToProductDTO.ConfigureProductMapster(baseUrl);
        }
    }
}
