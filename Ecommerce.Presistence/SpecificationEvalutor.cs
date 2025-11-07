using Ecommerce.Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Persistence
{
    internal class SpecificationEvalutor
    {
        public static IQueryable<T> GetQuery<T,Tkey>(IQueryable<T> EntryPoint
        , ISpecifications<T,Tkey> specifications) where T : Domain.Entities.BaseEntity<Tkey>
        {
            IQueryable<T> query = EntryPoint;


            if (specifications is not null && specifications.Includs.Any())
            {
                if(specifications.Criteria is not null)
                {
                    query = query.Where(specifications.Criteria);
                }
                query = specifications.Includs
                    .Aggregate(query, (current, include) => current.Include(include));
            }
            return query;
        }
    }
}
