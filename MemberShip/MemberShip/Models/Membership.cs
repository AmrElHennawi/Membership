using System.ComponentModel.DataAnnotations.Schema;

namespace MemberShip.Models
{
    public enum MembershipStatus
    {
        Active,
        Expired,
        Pending,
        Cancelled,
    }

    public class Membership
    {
        public int Id { get; set; }

        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;

        public int PlanId { get; set; }
        public Plan Plan { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public int DurationDays { get; set; }

        public DateTime? CancelledAt { get; set; }

        [NotMapped]
        public DateTime EndDate => StartDate.AddDays(DurationDays);

        [NotMapped]
        public MembershipStatus Status => GetStatus(DateTime.UtcNow);

        [NotMapped]
        public bool CanCancel => Status is MembershipStatus.Active or MembershipStatus.Pending;

        public MembershipStatus GetStatus(DateTime now)
        {
            if (CancelledAt.HasValue) return MembershipStatus.Cancelled;
            if (StartDate > now) return MembershipStatus.Pending;
            return EndDate > now ? MembershipStatus.Active : MembershipStatus.Expired;
        }

        public void Cancel(DateTime now)
        {
            if (!CanCancel)
                throw new InvalidOperationException($"A membership that is {Status} cannot be cancelled.");

            CancelledAt = now;
        }
    }
}
