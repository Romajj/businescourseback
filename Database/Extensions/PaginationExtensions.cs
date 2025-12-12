using System.Linq.Expressions;
using businessKyrsBack.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace businessKyrsBack.Extensions
{
    public static class BaseEntityExtensions
    {
        public static async Task<PaginationModel<TDto>> GetPaginationResponse<TEntity, TDto>(
            this IQueryable<TEntity> query,
            GetPaginatedRequest request,
            Expression<Func<TEntity, TDto>> selector,
            CancellationToken cancellationToken
        )
            where TEntity : BaseEntity
        {
            var count = await query.Select(selector).CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((request.Page - 1) * request.Count)
                .Take(request.Count)
                .Select(selector)
                .ToListAsync(cancellationToken);

            return new PaginationModel<TDto>
            {
                PageCount = Math.Ceiling(count / (double)request.Count),
                TotalItems = count,
                Items = items,
            };
        }

        public static Task<PaginationModel<TEntity>> GetPaginationResponse<TEntity>(
            this IQueryable<TEntity> query,
            GetPaginatedRequest request,
            CancellationToken cancellationToken
        )
            where TEntity : BaseEntity
        {
            return query.GetPaginationResponse(
                request,
                x => x,
                cancellationToken
            );
        }
    }

    public record GetPaginatedRequest
    {
        public int Page { get; set; }
        public int Count { get; set; }
    }

    public class PaginationModel<T>
    {
        public double PageCount { get; set; }
        public int TotalItems { get; set; }
        public List<T> Items { get; set; }
    }
}
