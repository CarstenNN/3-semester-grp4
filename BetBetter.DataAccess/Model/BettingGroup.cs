using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.DataAccess.Model
{
    public class BettingGroup
    {
        public const int MaximumGroupMembers = 1;

        public int Id { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public int MaxMembers { get; set; } = MaximumGroupMembers;
        public int CurrentMembers { get; set; }

        public BettingGroup(int inId, string inGroupName, int inMaxMembers)
        {
            Id = inId;
            GroupName = inGroupName;
            MaxMembers = inMaxMembers;
        }

        public BettingGroup()
        {}
        
    }
}
