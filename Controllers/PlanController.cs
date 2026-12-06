using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MVC002.Context;
using MVC002.Entites;
using MVC002.Repositories.Classes;
using MVC002.Repositories.Interfaces;
using MVC002.ViewModels;
using System.Threading.Tasks;

namespace MVC002.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepo _PlanRepository;
        private readonly IMembershipRepo _MembershipRepo;

        public PlanController(IPlanRepo planRepo , IMembershipRepo membershipRepo)
        {
            _PlanRepository = planRepo;
            _MembershipRepo = membershipRepo;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _PlanRepository.GetAllAseync(ct);
            var planviewmodel = plans.Select(p => new PlansViewModel
            {
                Id = p.id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Price = p.Price
            });

            return View(planviewmodel);
        }
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            
         var Plan= await  _PlanRepository.GetByIdAsync(id, ct);
            if (Plan == null || !Plan.IsActive)
            {
                //show error messsage
               return RedirectToAction("Index");
            }
            var flag =await _MembershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now , ct);
            if (flag)
            {
                //show error message
                return RedirectToAction(nameof(Index));
            }
            var PlanViewModel = new EditPlanViewModel()
            {
                Name = Plan.Name,
                Price = Plan.Price,
                Description = Plan.Description,
                DurationDays = Plan.DurationDays
            };
            return View(PlanViewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id,EditPlanViewModel plan, CancellationToken ct = default)
        {
            if(!ModelState.IsValid) return View(plan);
            var PlanDb = await _PlanRepository.GetByIdAsync(id, ct);
            if (PlanDb == null || !PlanDb.IsActive)
            {
                //show error messsage
                return RedirectToAction("Index");
            }
            var flag = await _MembershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag)
            {
                //show error message
                return RedirectToAction(nameof(Index));
            }
            //apply changes
            PlanDb.Price = plan.Price;
            PlanDb.Description = plan.Description;
            PlanDb.DurationDays = plan.DurationDays;
            PlanDb.UpdateDate = DateTime.Now;
            //save changes
            var result = await _PlanRepository.SaveChangesAsync(ct);
            if (result > 0)
            {
                //Sucsess message
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, "Failde To Edit Plan");
            return View();
        }
    }
}
