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
        protected BaseSpecification(Expression<Func<T, bool>>? criteria)
        {
            Criteria = criteria;
        }
        protected void AddInclude(Expression<Func<T, object>> includeExpression)
        {
            Includs.Add(includeExpression);
        }
    }
}
