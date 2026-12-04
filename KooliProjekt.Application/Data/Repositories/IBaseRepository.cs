using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    /// <summary>
    /// Common data access operations that every repository shares.
    /// </summary>
    public interface IBaseRepository<T> where T : class
    {
        Task<T> Get(int id, CancellationToken cancellationToken = default);

        Task<List<T>> List(CancellationToken cancellationToken = default);

        IQueryable<T> Query();

        Task Add(T entity, CancellationToken cancellationToken = default);

        Task Update(T entity, CancellationToken cancellationToken = default);

        Task Remove(T entity, CancellationToken cancellationToken = default);

        Task RemoveRange(IEnumerable<T> entities, CancellationToken cancellationToken = default);

        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// Default implementation that works on top of a single DbSet.
    /// A repository of one Data class can override Get or List when the query
    /// needs Include() to load related data.
    /// Add, Update and Remove only stage the change; it is written to the database
    /// by SaveChangesAsync of the repository or of the unit of work.
    /// </summary>
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected readonly ApplicationDbContext DbContext;
        protected readonly DbSet<T> DbSet;

        public BaseRepository(ApplicationDbContext dbContext)
        {
            DbContext = dbContext;
            DbSet = dbContext.Set<T>();
        }

        public virtual async Task<T> Get(int id, CancellationToken cancellationToken = default)
        {
            return await DbSet.FindAsync(new object[] { id }, cancellationToken);
        }

        public virtual async Task<List<T>> List(CancellationToken cancellationToken = default)
        {
            return await DbSet.AsNoTracking().ToListAsync(cancellationToken);
        }

        public IQueryable<T> Query()
        {
            return DbSet.AsQueryable();
        }

        public Task Add(T entity, CancellationToken cancellationToken = default)
        {
            DbSet.Add(entity);

            return Task.CompletedTask;
        }

        public Task Update(T entity, CancellationToken cancellationToken = default)
        {
            DbSet.Update(entity);

            return Task.CompletedTask;
        }

        public Task Remove(T entity, CancellationToken cancellationToken = default)
        {
            DbSet.Remove(entity);

            return Task.CompletedTask;
        }

        public Task RemoveRange(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        {
            DbSet.RemoveRange(entities);

            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await DbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
