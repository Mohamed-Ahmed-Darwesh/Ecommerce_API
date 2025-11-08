using Ecommerce.Domain.Entities.ProductEntites;
using Ecommerce.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services.Specifications
{
    internal class ProductSpecificationHelper
    {
        public static Expression<Func<Product,bool>> GetProdCriteria(ProductQueryParams queryParams)
        {
            return P => (!queryParams.BrandId.HasValue || P.BrandId == queryParams.BrandId.Value) 
            && (!queryParams.TypeId.HasValue || P.TypeId == queryParams.TypeId.Value)
            && (string.IsNullOrEmpty(queryParams.Name) || P.Name.ToLower().Contains(queryParams.Name.ToLower()));
        }
    }
}
