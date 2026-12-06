using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MVC002.Context;
using MVC002.Entites;
using MVC002.Repositories.Interfaces;

namespace MVC002.Repositories.Classes
{
    public class PlanRepo : IPlanRepo
    {
        private readonly GymDbContext _Context;
        public PlanRepo(GymDbContext context)
        {
            _Context = context;
        }
        public async Task<IEnumerable<Plan>> GetAllAseync(CancellationToken ct = default)
        {
            return await _Context.Plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan?> GetByIdAsync(int Id, CancellationToken ct)
        {
            return await _Context.Plans.FindAsync(Id , ct);
            
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct)
        {
            try
            {
                return await _Context.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
