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
        public static IQueryable<T> GetQuery<T, Tkey>(IQueryable<T> EntryPoint
        , ISpecifications<T, Tkey> specifications) where T : Domain.Entities.BaseEntity<Tkey>
        {
            IQueryable<T> query = EntryPoint;


            if (specifications is not null)
            {
                if (specifications.Criteria is not null)
                {
                    query = query.Where(specifications.Criteria);
                }
                if (specifications.Includs.Any())
                {
                    query = specifications.Includs
                    .Aggregate(query, (current, include) => current.Include(include));
                }
                if (specifications.OrderBy is not null)
                {
                    query = query.OrderBy(specifications.OrderBy);
                }
                else if (specifications.OrderByDesc is not null)
                {
                    query = query.OrderByDescending(specifications.OrderByDesc);
                }
                if (specifications.IsPaginationEnabled)
                {
                    query = query.Skip(specifications.Skip).Take(specifications.Take);
                }
            }
            return query;
        }
    }
}
