using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MVC002.Context;
using MVC002.Entites;
using MVC002.Repositories.Classes;
using MVC002.Repositories.Interfaces;
using MVC002.Services.Interfaces;
using MVC002.ViewModels;
using System.Threading.Tasks;

namespace MVC002.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
           var plans = await _planService.GetPlansAsync(ct);

            return View(plans);
        }
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
         var plan =await _planService.GetPlanToUpdate(id , ct);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "This plan can't be updated";
                return RedirectToAction("Index");
            }
            return View(plan);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id,EditPlanViewModel plan, CancellationToken ct = default)
        {
            if(!ModelState.IsValid) return View(plan);
            var result = await _planService.UpdatePlan(id, plan, ct);
            if (result is true)
            {
                TempData["SuccessMessage"] = "The Plan Updated Successfully";
                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed To Update Plan");
                return View(plan);
            }    
        }
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result =await _planService.UpdateStatus(id, ct);
            if (result )
            {
                TempData["SuccessMessage"] = "Plan Status Updated! ";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Update Plan Status";
            }
            return RedirectToAction("Index");
        }
    }
}
