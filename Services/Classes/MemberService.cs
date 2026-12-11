using MVC002.Entites;
using MVC002.Repositories.Interfaces;
using MVC002.Services.Interfaces;
using MVC002.ViewModels;

namespace MVC002.Services.Classes
{
    public class MemberService : IMemberServiceInterface
    {
        private readonly IMemberInterface _memberRepo;
        public MemberService(IMemberInterface memberRpo)
        {
            _memberRepo = memberRpo; 
        }

        public async Task<bool> AddMember(MemberCreateVM member, CancellationToken ct = default)
        {
            if(await _memberRepo.AnyAsync(m => m.Phone == member.Phone || m.Email == member.Email))
            {
                return false;
            }
            var vm = new Member()
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender,
                CreateDate = DateTime.Now,
                DOB = member.DateOfBirth,
                Address = new Address { BuildingNumber = member.BuildingNumber , Street = member.Street  , Country = member.City}
            };
            return await _memberRepo.AddMember(vm, ct) > 0;
        }

        public async Task<IEnumerable<MembersViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var Members = await _memberRepo.GetAllMemberAsync(ct);
            var MemberViewModel = Members.Select(M => new MembersViewModel
            {
                Id = M.id,
                Email = M.Email,
                Name = M.Name,
                Phone = M.Phone,
                Gender = M.Gender.ToString()
            });
            return MemberViewModel;
        }

        public async Task<MemberDetailsVM?> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetMemberByIdAsync(id, ct);
            if(member == null) return null;
            var viewmodel = new MemberDetailsVM();

            viewmodel.Id = member.id;
            viewmodel.Email = member.Email;
            viewmodel.Name = member.Name;
            viewmodel.Phone = member.Phone;
            viewmodel.Gender = member.Gender.ToString();
            viewmodel.DateOfBirth = member.DOB.ToShortDateString();
            viewmodel.Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.Country}";
            return viewmodel;
            
        }
    }
}
