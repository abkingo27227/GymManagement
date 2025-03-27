namespace GymManagement.Models.ViewModal
{

    public class MembershipStatsReport
    {
        public int TotalActiveMembers { get; set; }
        public int NewMembersThisMonth { get; set; }
        public int ExpiringMemberships { get; set; }
        public Dictionary<string, int> MembersByType { get; set; }
        // Add more properties as needed
    }
}
