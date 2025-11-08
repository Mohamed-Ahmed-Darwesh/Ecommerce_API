using Ecommerce.Domain.Entities.ProductEntites;
using Ecommerce.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services.Specifications
{
    internal class ProductTypeBrandSpecification: BaseSpecification<Product , int>
    {
        public ProductTypeBrandSpecification(int id) : base(p => p.Id == id)
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
        }
        public ProductTypeBrandSpecification(ProductQueryParams productQueryParams)
            :base
            (
                ProductSpecificationHelper.GetProdCriteria(productQueryParams)
            )
        {
        AddInclude(p => p.ProductBrand);
        AddInclude(p => p.ProductType);
            switch (productQueryParams.Sort)
            {
                case ProductSortingEnum.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingEnum.NameDesc:
                    AddOrderByDesc(p => p.Name );
                    break;
                case ProductSortingEnum.PriceAsc:
                    AddOrderBy(p => p.Price );
                    break;
                case ProductSortingEnum.PriceDesc:
                    AddOrderByDesc(p => p.Price);
                    break;
                default:
                    AddOrderBy(p => p.Id);
                    break;
            }    
        ApplyPagination(productQueryParams.PageSize, productQueryParams.PageIndex);
        }
    }
}
