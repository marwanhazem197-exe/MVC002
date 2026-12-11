using Microsoft.AspNetCore.Mvc;
using MVC002.Entites;
using MVC002.ViewModels;
using System.Linq.Expressions;

namespace MVC002.Repositories.Interfaces
{
    public interface IMemberInterface
    {
        public Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct);
        Task<Member?> GetMemberByIdAsync(int id , CancellationToken ct = default);
        Task<int?> AddMember(Member Member, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate , CancellationToken ct = default);

    }
}
