using Microsoft.Extensions.Configuration;

namespace Test.Core.Utils
{
    public static class ConfigurationUtils
    {
        private static IConfiguration? _configuration;

        public static IConfiguration InitConfiguration(string path)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile(path, optional: true, reloadOnChange: true)
                .Build();
            _configuration = configuration;
            return configuration;
        }

        public static string GetConfigurationByKey(string key, IConfiguration? configuration = null)
        {
            if (configuration == null && _configuration == null)
            {
                throw new InvalidOperationException("Configuration is not initialized. Please call InitConfiguration method first.");
            }
            var value = configuration == null ? _configuration![key] : configuration[key];
            if (!string.IsNullOrEmpty(value))
            {
                return value;
            }
            throw new ArgumentException($"Key '{key}' not found in configuration.");
        }
    }
}

