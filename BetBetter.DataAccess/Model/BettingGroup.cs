using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.DataAccess.Model
{
    public class BettingGroup
    {
        public int Id { get; set; }
        public string GroupName { get; set; } = string.Empty; // Uden string.Empty får vi CS8618 i vores parameterløse constructor
        public int MaxMembers { get; set; }
        public int MembersCount { get; set; }

        public BettingGroup(int inId, string inGroupName, int inMaxMembers, int inMembersCount)
        {
            Id = inId;
            GroupName = inGroupName;
            MaxMembers = inMaxMembers;
            MembersCount = inMembersCount;
        }

        public BettingGroup()
        {}
        
    }
}
