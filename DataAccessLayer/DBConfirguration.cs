using Microsoft.Extensions.Configuration;
using System.IO;

namespace DataAccessLayer
{
    internal static class DbConfiguration
    {
        private static IConfiguration _configuration;

        static DbConfiguration()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            _configuration = builder.Build();
        }

        public static string GetConnectionString()
        {
            return _configuration.GetConnectionString("DefaultConnection");
        }
    }
}