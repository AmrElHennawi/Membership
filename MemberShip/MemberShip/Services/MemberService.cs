using MemberShip.Models;
using MemberShip.Repositories;

namespace MemberShip.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _members;

        public MemberService(IMemberRepository members) => _members = members;

        
    }
}
