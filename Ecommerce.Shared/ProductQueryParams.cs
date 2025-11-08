using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Shared
{
    public class ProductQueryParams
    {
        public int? BrandId { get; set; }
        public int? TypeId { get; set; }
        public string? Name { get; set; }
        public ProductSortingEnum? Sort { get; set; }
        private int _pageIndex =1 ;
        private int _pageSize =DefPageSize;
        private const int MaxPageSize = 25;
        private const int DefPageSize = 5;
        public int PageIndex
        {
            get => _pageIndex;
            set => _pageIndex = (value <= 0) ? 1 : value;
        }
        public int PageSize
        {
            get => _pageSize;
            set 
            {
                if ( value <= 5)
                {
                    _pageSize = DefPageSize;
                }
                else if ( value >= 50)
                {
                    _pageSize = MaxPageSize;
                }
                else
                {
                    _pageSize = value;
                }
            }
        }
    }
}
