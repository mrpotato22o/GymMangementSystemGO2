using GymManagement.Repositories.Classes;
using GymManagement.Repositories.Interfaces;
using GymManagement.ViewModels;
using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    // CLR
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(
            IPlanRepository planRepository,
            IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }



        [HttpGet] // BaseUrl/Plan/Index
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);


            // Mapping

            var planViewModels = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive,
                Price = P.Price,
            });


            // ViewData
            //ViewData["Data01"] = "Hello From ViewData";

            // ViewBag
            //ViewBag.Data02 = "Hello From ViewBag";

            // TempData
            //TempData["Data03"] = "Hello From TempDate";




            return View(planViewModels);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                // TODO: Show Error Message

                TempData["ErrorMessage"] = "This Plan Can't Be Updated";

                return RedirectToAction(nameof(Index));
            }
            var flag = await _membershipRepository.AnyAsync(M => M.Id == id && M.EndDate > DateTime.Now, ct);

    if (flag)
            {
                // TODO: Show Error Message

                TempData["ErrorMessage"] = "This Plan Can't Be Updated";

                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan ,CancellationToken ct = default)
        {


            // Here
            // Check Data
            if (!ModelState.IsValid) return View(plan); // Server Side Validation


            var planFromDb = await _planRepository.GetByIdAsync( id, ct);

            if (planFromDb is null || !planFromDb.IsActive)
            {
                // TODO: Show Error Message

                TempData["ErrorMessage"] = "This Plan Can't Be Updated";

                return RedirectToAction(nameof(Index));
            }
            var flag = await _membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);


            if (flag)
            {
                // TODO: Show Error Message

                TempData["ErrorMessage"] = "This Plan Can't Be Updated";

                return RedirectToAction(nameof(Index));
            }



            // Plan --> Casting --> EditPlanViewModel
            // Mapping

            var planViewModel = new EditPlanViewModel()
            {
                PlanName = plan.PlanName,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };

            return View(plan);


            // Apply Update

            planFromDb.Price = plan.Price;
            planFromDb.Description = plan.Description;
            planFromDb.DurationDays = plan.DurationDays;
            planFromDb.UpdateAt = DateTime.Now;


            var result = await _planRepository.UpdateAsync(ct) > 0;
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan Failed To Update");
                return View(plan);
            }
        }


    }


}

