using MVC002.Entites;
using System.Linq.Expressions;

namespace MVC002.Repositories.Interfaces
{
    public interface IMembershipRepo
    {
        Task<bool> AnyAsync(Expression<Func<MemberPlan, bool>> predicate , CancellationToken ct);
    }
}
