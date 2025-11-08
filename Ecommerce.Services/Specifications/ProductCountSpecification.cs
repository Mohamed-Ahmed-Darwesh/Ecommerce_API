using Ecommerce.Domain.Entities.ProductEntites;
using Ecommerce.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services.Specifications
{
    internal class ProductCountSpecification: BaseSpecification<Product, int>
    {
        public ProductCountSpecification(ProductQueryParams productQueryParams)
            : base
            (
                 ProductSpecificationHelper.GetProdCriteria(productQueryParams)
            )
        {

        }
    }
}
