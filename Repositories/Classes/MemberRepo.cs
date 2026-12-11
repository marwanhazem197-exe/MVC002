using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC002.Context;
using MVC002.Entites;
using MVC002.Repositories.Interfaces;
using MVC002.ViewModels;
using System.Linq.Expressions;

namespace MVC002.Repositories.Classes
{
    public class MemberRepo : IMemberInterface
    {
        private readonly GymDbContext context;

        public MemberRepo(GymDbContext context)
        {
            this.context = context;
        }

        public async Task<int?> AddMember(Member member, CancellationToken ct = default)
        {
            context.Add(member);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
             return await context.Members.AnyAsync(predicate, ct);    
        }

        public async Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct)
        {
            return await context.Members.AsNoTracking().ToListAsync();
        }

        public async Task<Member?> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
            return await context.Members.FindAsync(id);
            
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await context.SaveChangesAsync();

            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
