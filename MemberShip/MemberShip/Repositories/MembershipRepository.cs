using MemberShip.Data;
using MemberShip.Models;
using Microsoft.EntityFrameworkCore;

namespace MemberShip.Repositories
{
    public class MembershipRepository : Repository<Membership>, IMembershipRepository
    {
        public MembershipRepository(AppDbContext context) : base(context) { }

        public Task<List<Membership>> GetAllWithDetailsAsync(MembershipStatus? status = null)
        {
            var now = DateTime.UtcNow;

            IQueryable<Membership> query = Set.AsNoTracking()
                                              .Include(ms => ms.Member)
                                              .Include(ms => ms.Plan);

            query = status switch
            {
                MembershipStatus.Cancelled => query.Where(ms => ms.CancelledAt != null),
                MembershipStatus.Pending => query.Where(ms => ms.CancelledAt == null && ms.StartDate > now),
                MembershipStatus.Active => query.Where(ms => ms.CancelledAt == null
                                                             && ms.StartDate <= now
                                                             && ms.StartDate.AddDays(ms.DurationDays) > now),

                MembershipStatus.Expired => query.Where(ms => ms.CancelledAt == null
                                                              && ms.StartDate.AddDays(ms.DurationDays) <= now),
                _ => query
            };

            return query.OrderByDescending(ms => ms.StartDate).ToListAsync();
        }

        public Task<Membership?> GetWithDetailsAsync(int id) =>
            Set.Include(ms => ms.Member)
               .Include(ms => ms.Plan)
               .FirstOrDefaultAsync(ms => ms.Id == id);

        public Task<bool> HasOverlappingMembershipAsync(int memberId, DateTime start, DateTime end) =>
            Set.AnyAsync(ms => ms.MemberId == memberId
                               && ms.CancelledAt == null
                               && ms.StartDate < end
                               && ms.StartDate.AddDays(ms.DurationDays) > start);
    }
}
