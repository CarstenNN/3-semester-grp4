namespace BetBetter.RestService.DTO
{
    public class CreateBettingGroupDTO
    {
        public string GroupName { get; set; }
        public int MaxMembers { get; set; }
        public int MembersCount { get; set; }
    }
}
