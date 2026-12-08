using MemberShip.Models;

namespace MemberShip.Repositories
{
    public interface IMembershipRepository : IRepository<Membership>
    {
        Task<List<Membership>> GetAllWithDetailsAsync(MembershipStatus? status = null);
        Task<Membership?> GetWithDetailsAsync(int id);
    }
}
