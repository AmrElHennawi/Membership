using System.Linq.Expressions;
using MemberShip.Data;
using Microsoft.EntityFrameworkCore;

namespace MemberShip.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext Context;
        protected readonly DbSet<T> Set;

        public Repository(AppDbContext context)
        {
            Context = context;
            Set = context.Set<T>();
        }

        public virtual Task<List<T>> GetAllAsync() => Set.AsNoTracking().ToListAsync();

        public virtual async Task<T?> GetByIdAsync(int id) => await Set.FindAsync(id);

        public Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate) =>
            Set.AsNoTracking().Where(predicate).ToListAsync();

        public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate) => Set.AnyAsync(predicate);

        public async Task AddAsync(T entity) => await Set.AddAsync(entity);

        public void Update(T entity) => Set.Update(entity);

        public void Remove(T entity) => Set.Remove(entity);

        public Task<int> SaveChangesAsync() => Context.SaveChangesAsync();
    }
}
