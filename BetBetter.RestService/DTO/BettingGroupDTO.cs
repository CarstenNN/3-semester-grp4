namespace BetBetter.RestService.DTO
{
    public class BettingGroupDTO
    {

        public int Id { get; set; }
        public string GroupName { get; set; }
        public int MaxMembers { get; set; }
        public int MembersCount { get; set; }

        public BettingGroupDTO(int inId, string inGroupName, int inMaxMembers, int inMembersCount)
        {
            Id = inId;
            GroupName = inGroupName;
            MaxMembers = inMaxMembers;
            MembersCount = inMembersCount;
        }

        public BettingGroupDTO()
        { }

    }
}

