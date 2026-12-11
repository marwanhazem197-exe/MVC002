using MVC002.Repositories.Classes;
using MVC002.Repositories.Interfaces;
using MVC002.Services.Interfaces;
using MVC002.ViewModels;

namespace MVC002.Services.Classes
{
    public class PlanServices : IPlanService
    {
        private readonly IPlanRepo _PlanRepository;
        private readonly IMembershipRepo _MembershipRepo;

        public PlanServices(IPlanRepo planRepo , IMembershipRepo MembershipRepo)
        {
            _PlanRepository = planRepo;
            _MembershipRepo = MembershipRepo;
        }
        public async Task<IEnumerable<PlansViewModel>> GetPlansAsync(CancellationToken ct = default)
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
            return planviewmodel;
        }

        public async Task<EditPlanViewModel> GetPlanToUpdate(int id, CancellationToken ct = default)
        {
            var Plan = await _PlanRepository.GetByIdAsync(id, ct);
            if (Plan == null || !Plan.IsActive) return null;
            
            var flag = await _MembershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return null;
           
            var PlanViewModel = new EditPlanViewModel()
            {
                Name = Plan.Name,
                Price = Plan.Price,
                Description = Plan.Description,
                DurationDays = Plan.DurationDays
            };
            return PlanViewModel;
        }

        public async Task<bool> UpdatePlan(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var PlanDb = await _PlanRepository.GetByIdAsync(id, ct);
            if (PlanDb == null || !PlanDb.IsActive) return false;
            
            var flag = await _MembershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;
            
            //apply changes
            PlanDb.Price = plan.Price;
            PlanDb.Description = plan.Description;
            PlanDb.DurationDays = plan.DurationDays;
            PlanDb.UpdateDate = DateTime.Now;
            //save changes
            var result = await _PlanRepository.SaveChangesAsync(ct);
            if (result > 0)
            {
                return true;
            }
            else return false;
                
        }

        public async Task<bool> UpdateStatus(int id, CancellationToken ct = default)
        {
            var Plan = await _PlanRepository.GetByIdAsync(id, ct);
            if (Plan == null ) return false;

            var flag = await _MembershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;

            Plan.IsActive = !Plan.IsActive;
            Plan.UpdateDate = DateTime.Now;

            return await _PlanRepository.SaveChangesAsync(ct) > 0;
            

        }
    }
}
