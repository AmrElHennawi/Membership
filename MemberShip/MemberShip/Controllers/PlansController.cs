using MemberShip.Models;
using MemberShip.Services;
using Microsoft.AspNetCore.Mvc;

namespace MemberShip.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanService _planService;

        public PlansController(IPlanService planService) => _planService = planService;

        
    }
}
