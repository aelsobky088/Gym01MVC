using Gym01.Services.Interfaces;
using Gym01.ViewModels.Membership;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym01.Controllers
{
    [Authorize]
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }

        public async Task<IActionResult> Create(int? memberId,CancellationToken ct)
        {
            await PopulateDropDownListAsync(ct); return View(new CreateMembershipViewModel() { MemberId = memberId ?? 0, StartDate = DateTime.Now });
        }

        private async Task PopulateDropDownListAsync(CancellationToken ct)
        {
            ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownAsync(ct), "Id", "Name");
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _membershipService.CreateMembershipAsync(model, ct);

                if (result)
                {
                    TempData["SuccessMessage"] = "Membership created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Failed to create Membership");
            }
            await PopulateDropDownListAsync(ct);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership canceled successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to cancel Membership";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
