using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.DataAccess.Test
{
    internal class ConfigurationHelper
    {
        // IConfigurationRoot entends IConfiguration 

        internal static IConfigurationRoot GetIConfigurationRoot()
        {
            IConfigurationRoot configRoot = new ConfigurationBuilder()

                .AddJsonFile("appsettings.json")

                .AddEnvironmentVariables()

                .Build();

            return configRoot;
        }
    }
}
