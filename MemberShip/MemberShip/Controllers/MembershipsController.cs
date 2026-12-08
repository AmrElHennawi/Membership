using MemberShip.Models;
using MemberShip.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MemberShip.Controllers
{
    public class MembershipsController : Controller
    {
        private readonly IMembershipService _membershipService;
        private readonly IMemberService _memberService;
        private readonly IPlanService _planService;

        public MembershipsController(
            IMembershipService membershipService,
            IMemberService memberService,
            IPlanService planService)
        {
            _membershipService = membershipService;
            _memberService = memberService;
            _planService = planService;
        }

        public async Task<IActionResult> Index(MembershipStatus? status)
        {
            ViewBag.Status = status;
            ViewBag.Statuses = new SelectList(Enum.GetValues<MembershipStatus>(), status);
            return View(await _membershipService.GetAllAsync(status));
        }

        public async Task<IActionResult> Details(int id)
        {
            var membership = await _membershipService.GetByIdAsync(id);
            return membership is null ? NotFound() : View(membership);
        }

        public async Task<IActionResult> Create(int? memberId)
        {
            var model = new SubscribeViewModel { MemberId = memberId };
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SubscribeViewModel model)
        {
            if (model.MemberId is null)
                ModelState.AddModelError(nameof(model.MemberId), "Please select a member.");
            if (model.PlanId is null)
                ModelState.AddModelError(nameof(model.PlanId), "Please select a plan.");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _membershipService.SubscribeAsync(model.MemberId!.Value, model.PlanId!.Value, model.StartDate);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                return View(model);
            }

            TempData["Success"] = "Subscription created.";
            return RedirectToAction(nameof(Details), new { id = result.Value!.Id });
        }


        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _membershipService.CancelAsync(id);
            if (result.IsNotFound)
                return NotFound();

            if (result.Succeeded)
                TempData["Success"] = "Membership cancelled.";
            else
                TempData["Error"] = result.Error;

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
