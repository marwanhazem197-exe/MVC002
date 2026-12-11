using MVC002.ViewModels;

namespace MVC002.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlansViewModel>> GetPlansAsync(CancellationToken ct = default);
        Task<EditPlanViewModel> GetPlanToUpdate(int id, CancellationToken ct = default);
        Task<bool> UpdatePlan(int id, EditPlanViewModel plan,CancellationToken ct = default);
        Task<bool> UpdateStatus(int id, CancellationToken ct = default);
    }
}
