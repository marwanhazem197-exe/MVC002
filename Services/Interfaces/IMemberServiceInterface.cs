using MVC002.Entites;
using MVC002.ViewModels;

namespace MVC002.Services.Interfaces
{
    public interface IMemberServiceInterface
    {
        Task<IEnumerable<MembersViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsVM?> GetMemberByIdAsync(int id , CancellationToken ct =default);
        Task<bool> AddMember(MemberCreateVM member , CancellationToken ct = default);
    }
}
