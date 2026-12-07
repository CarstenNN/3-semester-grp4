namespace BetBetter.ClientDesktop.Model
{
    public class BettingGroup
    {
        public int Id { get; set; }
        public string GroupName { get; set; }
        public int MaxMembers { get; set; }
        public int MembersCount { get; set; }

        public override string ToString()
        {
            return $"{GroupName} ({MembersCount}/{MaxMembers} medlemmer)";
        }
    }
}
