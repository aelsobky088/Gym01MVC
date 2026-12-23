using Gym01.Repositories.Classes;
using Gym01.Repositories.Interfaces;
using Gym01.Services.Classes;
using Gym01.Services.Interfaces;
using Gym01.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym01.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public IActionResult IndexTest()
        {
            return View();
        }

        // Get BaseUrl/Plan
        // Get BaseUrl/Plan/Index
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlansAsync(ct);
            return View(plans);
        }

        //Get BaseUrl/Plan/Edit/1
        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct)
        {
            var result = await _planService.GetPlanToUpdateAsync(id, ct);
            if(result is null)
            {
                TempData["ErrorMessage"] = "Can't Edit this plan";
                return RedirectToAction(nameof(Index));
            }
            return View (result);
        }

        //POST BaseUrl/Plan/Edit/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id,UpdatePlanViewModel updatedPlan,CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedPlan); //when get back, get back with the data he entered in the form
            }

            var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);
            if(!result)
            {
                ModelState.AddModelError("", "Failed to update this plan");
                return View(updatedPlan);
            }
            TempData["SuccessMessage"] = "Plan updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatusAsync (int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id,ct);
            if(result)
                TempData["SuccessMessage"] = "Plan status changed";
            else
                TempData["ErrorMessage"] = "Failed to change plan";

            return RedirectToAction(nameof(Index));
        }
    }
}
