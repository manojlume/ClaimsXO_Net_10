using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CXCSubstantiationDataExtractor.Utility;

namespace CXCSubstantiationDataExtractor
{
    internal class Startup
    {
        private readonly IConfiguration configuration;
        private readonly ConfigurationHelper configurationHelper;
        //private readonly IServiceProvider provider;
        internal Startup()
        {

            configuration = new ConfigurationBuilder()
                            .SetBasePath(Directory.GetCurrentDirectory())
                            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                            .Build();
            configurationHelper = new ConfigurationHelper(configuration);
             

            var services = new ServiceCollection();
            // add necessary services
            services.AddSingleton<IConfiguration>(configuration);
            services.AddSingleton<ConfigurationHelper>(configurationHelper);

            // build the pipeline
            //provider = services.BuildServiceProvider();
        }

        // access the built service pipeline
        //public IServiceProvider Provider => provider;

        // access the built configuration
        //public IConfiguration ConfigurationHelper => configuration;

        public ConfigurationHelper ConfigurationHelper => configurationHelper;

    }
}
