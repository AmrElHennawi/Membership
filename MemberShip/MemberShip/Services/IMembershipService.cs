using MemberShip.Models;

namespace MemberShip.Services
{
    public interface IMembershipService
    {
        Task<List<Membership>> GetAllAsync(MembershipStatus? status = null);
        Task<Membership?> GetByIdAsync(int id);
        Task<ServiceResult<Membership>> SubscribeAsync(int memberId, int planId, DateTime? startDate = null);
        Task<ServiceResult<Membership>> CancelAsync(int id);
    }
}
