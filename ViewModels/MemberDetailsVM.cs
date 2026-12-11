namespace MVC002.ViewModels
{
    public class MemberDetailsVM:MembersViewModel
    {
        public string DateOfBirth { get; set; }
        public string Address { get; set; }

        // Current Plan
        public string? PlanName { get; set; }
        public string? MembershipStatus { get; set; }
        public string? MembershipStartDate { get; set; }
        public string? MembershipEndDate { get; set; }
    }
}
