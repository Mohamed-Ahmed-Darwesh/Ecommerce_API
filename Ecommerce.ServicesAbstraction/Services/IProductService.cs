using Ecommerce.Shared;
using Ecommerce.Shared.DTOs.ProductDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.ServicesAbstraction.Services
{
    public interface IProductService
    {
        Task<ProductDTO> GetProductByIdAsync(int productId);
        Task<PaginatedResult<ProductDTO>> GetAllProductsAsync(ProductQueryParams productQueryParams);
        Task<IEnumerable<BrandDTO>> GetAllBrandsAsync();
        Task<IEnumerable<TypeDTO>> GetAllTypeAsync();
    }
}
