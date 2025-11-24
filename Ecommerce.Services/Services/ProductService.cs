using Ecommerce.Domain.Contracts;
using Ecommerce.Domain.Entities.ProductEntites;
using Ecommerce.Services.Exceptions;
using Ecommerce.ServicesAbstraction.Services;
using Ecommerce.Shared;
using Ecommerce.Shared.CommonExceptions;
using Ecommerce.Shared.DTOs.ProductDTOs;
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

        public async Task<IEnumerable<TypeDTO>> GetAllTypeAsync()
        {
            var Types = await unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            return Types.Adapt<IEnumerable<TypeDTO>>();
        }
        public async Task<PaginatedResult<ProductDTO>> GetAllProductsAsync(ProductQueryParams productQueryParams)
        {
            var Specifications = new Specifications.ProductTypeBrandSpecification(productQueryParams);
            var products = await unitOfWork.GetRepository<Product, int>().GetAllAsync(Specifications);
            IEnumerable<ProductDTO>? Data = products.Adapt<IEnumerable<ProductDTO>>();
            var CountSpec = new Specifications.ProductCountSpecification(productQueryParams);
            var TotalCount = await unitOfWork.GetRepository<Product, int>().CountAsync(CountSpec);
            return new PaginatedResult<ProductDTO>
            (
                productQueryParams.PageIndex,
                Data.Count(),
                TotalCount,
                Data
            );
        }
         public async Task<ProductDTO> GetProductByIdAsync(int productId)
        {
            var Specifications = new Specifications.ProductTypeBrandSpecification(productId);
            var products = await unitOfWork.GetRepository<Product, int>().GetByIdAsync(Specifications);
            if (products == null)
                Error.NotFound("Product.NotFound", $"Product with Id {productId} is not found");
            return products.Adapt<ProductDTO>();
        }
    }
}
