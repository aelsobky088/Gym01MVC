using Gym01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym01.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member> , IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Member?> GetMemberWithMembershipAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                                           .Include(M => M.Memberships
                                                          .OrderByDescending(Mb => Mb.StartDate)
                                                          .Take(1))
                                           .ThenInclude(Mb => Mb.Plan)
                                           .FirstOrDefaultAsync(M => M.Id == id, ct); //get memebership with its plan
        }

        public async Task<string?> GetPhotoAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                                           .Where(M => M.Id == id)
                                           .Select(M => M.Photo)
                                           .FirstOrDefaultAsync(ct);
        }
    }
}
