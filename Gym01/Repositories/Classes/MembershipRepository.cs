using Gym01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym01.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>> predicate = null, CancellationToken ct = default)
        {
            IQueryable<Membership> query = _dbContext.Memberships.AsNoTracking()
                                              .Include(M => M.Member)
                                              .Include(M => M.Plan);

            if(predicate is not null)
            {
                query = query.Where(predicate);
            }

            return await query.OrderBy(M=>M.StartDate).ToListAsync(ct);
        }

        //get the latest end date for a member's membership that is after the specified date
        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime dateTime, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AsNoTracking()
                                         .Where(m => m.MemberId == memberId && m.EndDate > dateTime)
                                         .Select(m => m.EndDate)
                                         .MaxAsync(endDate => (DateTime?)endDate, ct);
        }
    }
}
