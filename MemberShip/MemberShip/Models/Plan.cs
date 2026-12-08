using System.ComponentModel.DataAnnotations;

namespace MemberShip.Models
{
    public class Plan
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Duration { get; set; }

        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    }
}
