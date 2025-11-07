
using Ecommerce.Domain.Contracts;
using Ecommerce.Domain.Entities.ProductEntites;
using Ecommerce.ServicesAbstraction.Services;
using Ecommerce.Shared.ProductDTOs;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<BrandDTO>> GetAllBrandsAsync()
        {
            var Brands = await unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
            return Brands.Adapt<IEnumerable<BrandDTO>>();
        }

        public async Task<IEnumerable<ProductDTO>> GetAllProductsAsync()
        {
            var Specifications = new Specifications.Product_Type_Brand_Specification();
            var products = await unitOfWork.GetRepository<Product, int>().GetAllAsync(Specifications);
            return products.Adapt<IEnumerable<ProductDTO>>();
        }

        public async Task<IEnumerable<TypeDTO>> GetAllTypeAsync()
        {
            var Types = await unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            return Types.Adapt<IEnumerable<TypeDTO>>();
        }
        public async Task<ProductDTO> GetProductByIdAsync(int productId)
        {
            var Specifications = new Specifications.Product_Type_Brand_Specification(productId);
            var products = await unitOfWork.GetRepository<Product, int>().GetByIdAsync(Specifications);
            return products.Adapt<ProductDTO>();
        }
    }
}
