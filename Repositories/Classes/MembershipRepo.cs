using Microsoft.EntityFrameworkCore;
using MVC002.Context;
using MVC002.Entites;
using MVC002.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC002.Repositories.Classes
{
    public class MembershipRepo : IMembershipRepo
    {
        private readonly GymDbContext _Context;
        public MembershipRepo(GymDbContext Context) 
        {
            _Context = Context;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberPlan, bool>> predicate, CancellationToken ct)
        {
            return await _Context.MemberPlans.AnyAsync(predicate, ct);
        }
    }
}
