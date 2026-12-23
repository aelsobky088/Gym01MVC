using AutoMapper.Execution;
using Gym01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym01.Repositories.Classes
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly GymDbContext _dbContext;

        public GenericRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<int> AddAsync(T entity, CancellationToken ct = default)
        {
            _dbContext.Set<T>().Add(entity);
            return await SaveAsync(ct);
        }

        public Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
        => _dbContext.Set<T>().FindAsync([id], ct).AsTask();

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Set<T>().AnyAsync(predicate, ct);
        }

        public Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default)
        {
            if (predicate is not null)
                return _dbContext.Set<T>().CountAsync(predicate, ct);

            return _dbContext.Set<T>().CountAsync(ct);

        }

        public async Task<int> DeleteAsync(T entity, CancellationToken ct = default)
        {
            _dbContext.Set<T>().Remove(entity);
            return await SaveAsync(ct);
        }

        public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return await (tracking ? _dbContext.Set<T>().FirstOrDefaultAsync(predicate, ct) : _dbContext.Set<T>().AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct)
        {
            return await _dbContext.Set<T>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
