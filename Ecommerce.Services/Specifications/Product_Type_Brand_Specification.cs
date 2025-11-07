using Ecommerce.Domain.Entities.ProductEntites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services.Specifications
{
    internal class Product_Type_Brand_Specification: BaseSpecification<Product , int>
    {
        public Product_Type_Brand_Specification(int id) : base(p => p.Id == id)
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
        }
        public Product_Type_Brand_Specification():base(null)
        {
        AddInclude(p => p.ProductBrand);
        AddInclude(p => p.ProductType);
        }
    }
}
