using System.ComponentModel.DataAnnotations;

namespace MemberShip.Models
{
    public class Member
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Address { get; set; }


        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    }
}
