using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Shared
{
    public class PaginatedResult<TEntity>
    {
        public PaginatedResult(int pageIndex, int pageSize, int count, IEnumerable<TEntity> dataToReturn)
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
            Count = count;
            DataToReturn = dataToReturn;
        }

        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int Count { get; set; }
        public IEnumerable<TEntity> DataToReturn {get; set;}
    }
}
