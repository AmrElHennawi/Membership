using MemberShip.Data;
using MemberShip.Models;
using Microsoft.EntityFrameworkCore;

namespace MemberShip.Repositories
{
    public class PlanRepository : Repository<Plan>, IPlanRepository
    {
        public PlanRepository(AppDbContext context) : base(context) { }


    }
}
