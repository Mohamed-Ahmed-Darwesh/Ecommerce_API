using Ecommerce.Domain.Contracts;
using Ecommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services.Specifications
{
    internal abstract class BaseSpecification<T, Tkey> : ISpecifications<T, Tkey> where T : BaseEntity<Tkey>
    {
        public ICollection<Expression<Func<T, object>>> Includs { get; } = [];
        public Expression<Func<T, bool>>? Criteria { get; private set; }

        public Expression<Func<T, object>> OrderBy { get; private set;}
        public Expression<Func<T, object>> OrderByDesc { get; private set;}

        public int Take { get; private set; }

        public int Skip { get; private set; }

        public bool IsPaginationEnabled { get; private set; } 

        protected BaseSpecification(Expression<Func<T, bool>>? criteria)
        {
            Criteria = criteria;
        }
        protected void ApplyPagination(int pageSize, int pageIndex)
        {
            Skip = (pageIndex-1) * pageSize;
            Take = pageSize;
            IsPaginationEnabled = true;
        }
        protected void AddInclude(Expression<Func<T, object>> includeExpression)
        {
            Includs.Add(includeExpression);
        }
        protected void AddOrderBy(Expression<Func<T, object>> orderByExpression)
        {
            OrderBy = orderByExpression;
        }
        protected void AddOrderByDesc(Expression<Func<T, object>> orderByDescExpression)
        {
            OrderByDesc = orderByDescExpression;
        }
    }
}
