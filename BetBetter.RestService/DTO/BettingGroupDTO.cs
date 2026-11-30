namespace BetBetter.RestService.DTO
{
    public class BettingGroupDTO
    {

        public int Id { get; set; }
        public string GroupName { get; set; }
        public int MaxMembers { get; set; }

        public BettingGroupDTO(int inId, string inGroupName, int inMaxMembers)
        {
            Id = inId;
            GroupName = inGroupName;
            MaxMembers = inMaxMembers;
        }

        public BettingGroupDTO()
        { }

    }
}

