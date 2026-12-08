using MemberShip.Data;
using MemberShip.Models;
using Microsoft.EntityFrameworkCore;

namespace MemberShip.Repositories
{
    public class MemberRepository : Repository<Member>, IMemberRepository
    {
        public MemberRepository(AppDbContext context) : base(context) { }


    }
}
