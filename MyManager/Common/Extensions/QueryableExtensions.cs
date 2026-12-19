using Microsoft.EntityFrameworkCore;

namespace MyManager.Common.Extensions;

public static class QueryableExtensions
{
    extension<T>(IQueryable<T> query) where T : class
    {
        public Option<T> FirstOption()
        {
            var value = query.FirstOrDefault();
            return value.ToOption();
        }

        public async Task<Option<T>> FirstOptionAsync(CancellationToken ct = default)
        {
            var value = await query.FirstOrDefaultAsync(ct);
            return value.ToOption();
        }

        public async Task<Option<T>> FirstOptionAsync(
            System.Linq.Expressions.Expression<Func<T, bool>> predicate,
            CancellationToken ct = default)
        {
            var value = await query.FirstOrDefaultAsync(predicate, ct);
            return value.ToOption();
        }

        public Option<T> LastOption()
        {
            var value = query.LastOrDefault();
            return value.ToOption();
        }

        public async Task<Option<T>> LastOptionAsync(CancellationToken ct = default)
        {
            var value = await query.LastOrDefaultAsync(ct);
            return value.ToOption();
        }

        public async Task<Option<T>> LastOptionAsync(
            System.Linq.Expressions.Expression<Func<T, bool>> predicate,
            CancellationToken ct = default)
        {
            var value = await query.LastOrDefaultAsync(predicate, ct);
            return value.ToOption();
        }
    }

    extension<T>(IQueryable<T?> query) where T : struct
    {
        public Option<T> FirstOption()
        {
            var value = query.FirstOrDefault();
            return value.ToOption();
        }

        public async Task<Option<T>> FirstOptionAsync(CancellationToken ct = default)
        {
            var value = await query.FirstOrDefaultAsync(ct);
            return value.ToOption();
        }

        public async Task<Option<T>> FirstOptionAsync(
            System.Linq.Expressions.Expression<Func<T?, bool>> predicate,
            CancellationToken ct = default)
        {
            var value = await query.FirstOrDefaultAsync(predicate, ct);
            return value.ToOption();
        }

        public Option<T> LastOption()
        {
            var value = query.LastOrDefault();
            return value.ToOption();
        }

        public async Task<Option<T>> LastOptionAsync(CancellationToken ct = default)
        {
            var value = await query.LastOrDefaultAsync(ct);
            return value.ToOption();
        }

        public async Task<Option<T>> LastOptionAsync(
            System.Linq.Expressions.Expression<Func<T?, bool>> predicate,
            CancellationToken ct = default)
        {
            var value = await query.LastOrDefaultAsync(predicate, ct);
            return value.ToOption();
        }
    }
}