using Gym01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym01.Repositories.Classes
{
    public class SessionRepository : ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAsync(Session session, CancellationToken ct = default)
        {
            _dbContext.Sessions.Add(session);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(Session session, CancellationToken ct = default)
        {
            _dbContext.Sessions.Remove(session);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<Session?> FirstOrDefaultAsync(Expression<Func<Session, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return await (tracking ? _dbContext.Sessions.FirstOrDefaultAsync(predicate, ct) : _dbContext.Sessions.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AsNoTracking()
                                            .Include(S => S.Trainer)
                                            .OrderByDescending(S => S.StartDate)
                                            .ToListAsync(ct);
        }

        public async Task<Session?> GetSessionWithTrainerAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AsNoTracking()
                                            .Include(S => S.Trainer)
                                            .FirstOrDefaultAsync(S => S.Id == id, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await _dbContext.SaveChangesAsync(ct);
        }
    }
}