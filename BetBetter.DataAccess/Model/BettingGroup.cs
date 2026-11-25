using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.DataAccess.Model
{
    public class BettingGroup
    {
        public int Id { get; set; }
        public string GroupName { get; set; }
        public int MaxMembers { get; set; }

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
