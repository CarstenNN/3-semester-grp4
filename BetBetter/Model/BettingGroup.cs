namespace BetBetter.MVC.Model
{
    public class BettingGroup
    {
        public int Id { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public int MaxMembers { get; set; }
        public int MembersCount { get; set; }
    }
}