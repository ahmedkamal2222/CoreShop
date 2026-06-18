using CoreShop.Domain.Entities;
using CoreShop.Domain.Specifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreShop.Infrastructure.Data
{
    internal static class SpecificationEvaluator<TEntity> where TEntity : BaseEntity
    {
        public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> inputQuery, ISpecifications<TEntity> spec)
        {
            var query = inputQuery;              // Ex: _dbContext.Set<Prodcut>()

            // Where ==>
            if (spec.Criteria is not null)      // Ex: P => P.Id == 2
                query = query.Where(spec.Criteria);

            // Include ==>
            query = spec.Includes.Aggregate(query, (currentQuery, include) => currentQuery.Include(include));

            // Ex: _dbContext.Set<Prodcut>().Where(P => P.Id == 2).Include(P => P.Brand).Include(P => P.Category);

            // Sorting
            if (spec.OrderBy is not null)
                query = query.OrderBy(spec.OrderBy);

            else if (spec.OrderByDesc is not null)
                query = query.OrderByDescending(spec.OrderByDesc);

            return query;
        }
    }
}
