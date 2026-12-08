using System.ComponentModel.DataAnnotations;

namespace MemberShip.Models
{
    public class SubscribeViewModel
    {
        public int? MemberId { get; set; }

        public int? PlanId { get; set; }

        public DateTime? StartDate { get; set; }
    }
}
