using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Spielhub.Common;
using Spielhub.Data;
using Spielhub.Repositories.Interfaces;

namespace Spielhub.Repositories.Implementations
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext Context;
        protected readonly DbSet<T> DbSet;

        public GenericRepository(AppDbContext context)
        {
            Context = context;
            DbSet = context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(long id)
        {
            return await DbSet.FindAsync(id);
        }
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await DbSet.ToListAsync();
        }
        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await DbSet.Where(predicate).ToListAsync();
        }
        public async Task AddAsync(T entity)
        {
            await DbSet.AddAsync(entity);
        }
        public void Update(T entity)
        {
            DbSet.Update(entity);
        }

        public void Delete(T entity)
        {
            DbSet.Remove(entity);
        }
        public async Task<bool> SaveChangeAsync()
        {
            return await Context.SaveChangesAsync() > 0;
        }
    }
}

