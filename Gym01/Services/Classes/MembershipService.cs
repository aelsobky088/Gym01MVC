using AutoMapper;
using Gym01.Repositories.Interfaces;
using Gym01.Services.Interfaces;
using Gym01.ViewModels.Membership;

namespace Gym01.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepo;
        private readonly IMemberRepository _memberRepo;
        private readonly IPlanRepository _planRepo;
        private readonly IMapper _mapper;

        public MembershipService(IMembershipRepository membershipRepo,
                                 IMemberRepository memberRepo,
                                 IPlanRepository planRepo,
                                 IMapper mapper)
        {
            _membershipRepo = membershipRepo;
            _memberRepo = memberRepo;
            _planRepo = planRepo;
            _mapper = mapper;
        }

        public async Task<bool> CancelMembershipAsync(int id, CancellationToken ct = default)
        {
            var membership = await _membershipRepo.FirstOrDefaultAsync(M => M.Id == id && M.EndDate > DateTime.Now, true, ct);
            
            if(membership is null)
                return false;

            if (membership.StartDate > DateTime.Now) 
            {
                return await _membershipRepo.DeleteAsync(membership, ct) > 0;
            }
            else
            {
                membership.EndDate = DateTime.Now;
                membership.UpdatedAt = DateTime.Now;
                return await _membershipRepo.UpdateAsync(ct) > 0;
            }

        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            var isMemberExists = await _memberRepo.AnyAsync(M => M.Id == model.MemberId, ct);
            if(!isMemberExists)
                return false;

            var plan = await _planRepo.GetByIdAsync(model.PlanId, ct);
            if(plan is null || !plan.IsActive)
                return false;

            var startDate = model.StartDate ?? DateTime.Now;
            if(startDate<DateTime.Now.Date)
                return false;

            var latestEndDate = await _membershipRepo.GetLatestEndDateAsync(model.MemberId, DateTime.Now, ct);
            if(latestEndDate.HasValue && startDate < latestEndDate.Value)
                startDate = latestEndDate.Value;

            var membership = new Membership()
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays),
                CreatedAt = DateTime.Now
            };

            return await _membershipRepo.AddAsync(membership, ct) > 0;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct)
        {
            var memberships = await _membershipRepo.GetAllMembershipsWithMemberAndPlanAsync(ct: ct);

            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct)
        {
            var members = await _memberRepo.GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct)
        {
            var plans = await _planRepo.GetAllAsync(P=>P.IsActive,ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
