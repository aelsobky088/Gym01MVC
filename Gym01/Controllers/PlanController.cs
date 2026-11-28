using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym01.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext dbContext = new GymDbContext();
        public IActionResult IndexTest()
        {
            return View();
        }

        // Get BaseUrl/Plan
        // Get BaseUrl/Plan/Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var plans = await dbContext.Plans.ToListAsync();
            return View(plans);
        }
    }
}
