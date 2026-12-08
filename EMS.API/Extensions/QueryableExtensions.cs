using EMS.API.DTOs.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EMS.API.Extensions
{
    public static class QueryableExtensions
    {
        public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
            this IQueryable<T> query,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 20;

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<T>(items, totalCount, pageNumber, pageSize);
        }

        public static IQueryable<T> WhereIf<T>(
            this IQueryable<T> query,
            bool apply,
            Expression<Func<T, bool>> predicate)
        {
            return apply ? query.Where(predicate) : query;
        }

        public static IQueryable<T> IncludeIf<T>(
            this IQueryable<T> query,
            bool apply,
            Expression<Func<T, object>> navigationPropertyPath)
            where T : class
        {
            return apply ? query.Include(navigationPropertyPath) : query;
        }

        public static IOrderedQueryable<T> OrderByDirection<T, TKey>(
            this IQueryable<T> query,
            Expression<Func<T, TKey>> keySelector,
            bool descending)
        {
            return descending
                ? query.OrderByDescending(keySelector)
                : query.OrderBy(keySelector);
        }

        public static IOrderedQueryable<T> ThenByDirection<T, TKey>(
            this IOrderedQueryable<T> query,
            Expression<Func<T, TKey>> keySelector,
            bool descending)
        {
            return descending
                ? query.ThenByDescending(keySelector)
                : query.ThenBy(keySelector);
        }
    }
}