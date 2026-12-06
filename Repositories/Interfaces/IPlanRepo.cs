using MVC002.Entites;

namespace MVC002.Repositories.Interfaces
{
    public interface IPlanRepo
    {
        Task<IEnumerable<Plan>> GetAllAseync(CancellationToken ct);
        Task<Plan?> GetByIdAsync(int Id,CancellationToken ct);
        Task<int> SaveChangesAsync(CancellationToken ct);
    }
}
