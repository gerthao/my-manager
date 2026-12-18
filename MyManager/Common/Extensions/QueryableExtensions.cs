using Microsoft.EntityFrameworkCore;

namespace MyManager.Common.Extensions;

public static class QueryableExtensions
{
    extension<T>(IQueryable<T> query) where T : class
    {
        public Option<T> FirstOption()
        {
            var value = query.FirstOrDefault();
            return value is null ? Option<T>.None : Option<T>.Some(value);
        }

        public async Task<Option<T>> FirstOptionAsync(CancellationToken ct = default)
        {
            var value = await query.FirstOrDefaultAsync(ct);
            return value is null ? Option<T>.None : Option<T>.Some(value);
        }

        public Option<T> LastOption()
        {
            var value = query.LastOrDefault();
            return value is null ? Option<T>.None : Option<T>.Some(value);
        }

        public async Task<Option<T>> LastOptionAsync(CancellationToken ct = default)
        {
            var value = await query.LastOrDefaultAsync(ct);
            return value is null ? Option<T>.None : Option<T>.Some(value);
        }
    }

    extension<T>(IQueryable<T?> query) where T : struct
    {
        public Option<T> FirstOption()
        {
            var value = query.FirstOrDefault();
            return value.HasValue ? Option<T>.Some(value.Value) : Option<T>.None;
        }

        public async Task<Option<T>> FirstOptionAsync(CancellationToken ct = default)
        {
            var value = await query.FirstOrDefaultAsync(ct);
            return value.HasValue ? Option<T>.Some(value.Value) : Option<T>.None;
        }

        public Option<T> LastOption()
        {
            var value = query.LastOrDefault();
            return value.HasValue ? Option<T>.Some(value.Value) : Option<T>.None;
        }

        public async Task<Option<T>> LastOptionAsync(CancellationToken ct = default)
        {
            var value = await query.LastOrDefaultAsync(ct);
            return value.HasValue ? Option<T>.Some(value.Value) : Option<T>.None;
        }
    }
}
