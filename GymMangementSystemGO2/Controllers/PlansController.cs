using GymManagementSystemG02.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02.Controllers
{
    public class PlansController : Controller
    {
        //    // BaseUrl/Plans/Test
        //    public IActionResult Test()
        //    {
        //        return View(); // Razor Page Test
        //    }

        // List All Plans
        public async Task<IActionResult> Index()
        {
            using GymDbContext context = new GymDbContext();

            var plans = await context.Plans.ToListAsync();

            return View(plans); // Passing Plans To The Index View
        }


    }
}
