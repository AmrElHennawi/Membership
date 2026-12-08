using MemberShip.Models;
using MemberShip.Services;
using Microsoft.AspNetCore.Mvc;

namespace MemberShip.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService) => _memberService = memberService;

    }
}
