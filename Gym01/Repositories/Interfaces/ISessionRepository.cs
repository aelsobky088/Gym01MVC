using System.Linq.Expressions;

namespace Gym01.Repositories.Interfaces
{
    public interface ISessionRepository
    {
        Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default);
        Task<Session?> GetSessionWithTrainerAsync(int id, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct = default);
        Task<int> AddAsync(Session session, CancellationToken ct = default);
        Task<Session?> FirstOrDefaultAsync(Expression<Func<Session, bool>> predicate, bool tracking = false, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Session session, CancellationToken ct = default);
    }
}