using MemberShip.Models;
using MemberShip.Repositories;

namespace MemberShip.Services
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _memberships;
        private readonly IMemberRepository _members;
        private readonly IPlanRepository _plans;

        public MembershipService(
            IMembershipRepository memberships,
            IMemberRepository members,
            IPlanRepository plans)
        {
            _memberships = memberships;
            _members = members;
            _plans = plans;
        }

        public Task<List<Membership>> GetAllAsync(MembershipStatus? status = null) =>
            _memberships.GetAllWithDetailsAsync(status);

        public Task<Membership?> GetByIdAsync(int id) => _memberships.GetWithDetailsAsync(id);

        public async Task<ServiceResult<Membership>> SubscribeAsync(int memberId, int planId, DateTime? startDate = null)
        {
            var now = DateTime.UtcNow;

            if (await _members.GetByIdAsync(memberId) is null)
                return ServiceResult<Membership>.NotFound("Member not found.");

            var plan = await _plans.GetByIdAsync(planId);
            if (plan is null)
                return ServiceResult<Membership>.NotFound("Plan not found.");

            if (startDate.HasValue && startDate.Value.Date < now.Date)
                return ServiceResult<Membership>.Fail("Start date cannot be in the past.");

            var start = startDate is null || startDate.Value.Date == now.Date ? now : startDate.Value.Date;
            var end = start.AddDays(plan.Duration);

            var membership = new Membership
            {
                MemberId = memberId,
                PlanId = planId,
                StartDate = start,
                DurationDays = plan.Duration
            };

            await _memberships.AddAsync(membership);
            await _memberships.SaveChangesAsync();
            return ServiceResult<Membership>.Success(membership);
        }

        public async Task<ServiceResult<Membership>> CancelAsync(int id)
        {
            var membership = await _memberships.GetWithDetailsAsync(id);
            if (membership is null)
                return ServiceResult<Membership>.NotFound("Membrship not found.");

            if (!membership.CanCancel)
                return ServiceResult<Membership>.Fail($"a membership that is cancelled.");

            membership.Cancel(DateTime.UtcNow);
            await _memberships.SaveChangesAsync();
            return ServiceResult<Membership>.Success(membership);
        }
    }
}
