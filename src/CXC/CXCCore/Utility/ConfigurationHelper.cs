using log4net;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;

namespace CXCCore.Utility
{
    public static class ConfigurationHelper
    {
        private static readonly IConfiguration configuration;
        static ConfigurationHelper()
        {
            var builder = new ConfigurationBuilder()
           .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
           .AddJsonFile("appsettings.json");


           configuration = builder.Build();
        }

        public static string GetValue(string key, bool checkForKey=true)
        {
           // var builder = new ConfigurationBuilder()
           //.SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
           //.AddJsonFile("appsettings.json")
           // IConfiguration configuration = builder.Build();

            bool hasKey = configuration.GetChildren().Any(c => c.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
            if (!hasKey && checkForKey is false)
                return null;
            return configuration.GetValue<String>(key);
            
        }

        public static string GetValue(string sectionName, string key, bool checkForKey=true)
        {
            //var builder = new ConfigurationBuilder()
            //.SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            //.AddJsonFile("appsettings.json")
            //IConfiguration configuration = builder.Build();

            IConfigurationSection configSection = configuration.GetSection(sectionName);
            if ((configSection is null || !configSection.Exists()) && checkForKey is false)
                return null;
            bool hasKey = configSection.GetChildren().Any(c => c.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
            if (!hasKey && checkForKey is false)
                return null;
            return configSection.GetValue<String>(key);
        }
    }
}
