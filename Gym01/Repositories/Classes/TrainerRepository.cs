using Gym01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym01.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        {
            _dbContext.Trainers.Add(trainer);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
            _dbContext.Trainers.Remove(trainer);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return await (tracking ? _dbContext.Trainers.FirstOrDefaultAsync(predicate, ct) : _dbContext.Trainers.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AsNoTracking().ToListAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await _dbContext.SaveChangesAsync(ct);
        }
    }
}