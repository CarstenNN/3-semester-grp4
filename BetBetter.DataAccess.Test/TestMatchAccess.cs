using System;
using System.Collections.Generic;
using System.Text;
using BetBetter.DataAccess.DatabaseAccess;
using BetBetter.DataAccess.Model;
using Microsoft.Extensions.Configuration;

namespace BetBetter.DataAccess.Test
{
    public class TestMatchAccess
    {
        private readonly IConfiguration _inConfig;
        private readonly MatchAccess _matchAccess;

        public TestMatchAccess()
        {
            _inConfig = ConfigurationHelper.GetIConfigurationRoot();
            _matchAccess = new MatchAccess(_inConfig);
        }

        [Fact]
        public void GetMatchById_Test()
        {
            // Arrange
            int targetId = 1;

            // Act
            Match? foundMatch = _matchAccess.GetMatchById(targetId);

            // Assert
            Assert.NotNull(foundMatch);
            Assert.Equal(targetId, foundMatch.Id);
        }
    }
}