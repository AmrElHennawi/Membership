using MemberShip.Models;
using MemberShip.Repositories;

namespace MemberShip.Services
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _plans;

        public PlanService(IPlanRepository plans) => _plans = plans;


    }
}
