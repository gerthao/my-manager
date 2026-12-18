using Microsoft.EntityFrameworkCore;

namespace MyManager.Common.Extensions;

public static class DbSetExtensions
{
    extension<TEntity>(DbSet<TEntity> dbSet) where TEntity : class
    {
        public Option<TEntity> FindOption(object?[]? keyValues)
        {
            var entity = dbSet.Find(keyValues);

            return Option<TEntity>.Of(entity);
        }

        public async ValueTask<Option<TEntity>> FindOptionAsync(
            object?[]? keyValues,
            CancellationToken cancellationToken = default)
        {
            var entity = await dbSet.FindAsync(keyValues, cancellationToken);

            return Option<TEntity>.Of(entity);
        }
    }
}