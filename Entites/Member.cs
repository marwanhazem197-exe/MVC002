using System.Diagnostics.CodeAnalysis;

namespace MVC002.Entites
{
    public class Member : User
    {
        
        public string? Photo { get; set; }
        public ICollection<MemberPlan> MemberPlans { get; set; }
    }
}
