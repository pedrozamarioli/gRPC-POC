using GrpcClient.Config;
using System.Reflection;

namespace GrpcClient.Extensions
{    
    /// <summary>
    /// Public static class which overrides the IServiceCollection interface containing the application variable and logging configuration methods.
    /// </summary>
    public static class ServiceExtensions
    {
        /// <summary>
        /// Public static class to configure the application environment variables.
        /// </summary>
        /// <param name="services">The application IServiceCollection service object.</param>
        /// <returns>Void</returns>
        public static void ConfigureAppSettings(this IServiceCollection services)
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "local";
            var appSettings = new AppSettings();

            var configBuilder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", false, true)
                .AddJsonFile($"appsettings.{env}.json", false, true)
                .AddUserSecrets(Assembly.GetExecutingAssembly(), optional: true)
                .AddEnvironmentVariables();

            configBuilder.Build().Bind(appSettings);

            services.AddSingleton(appSettings);
        }
    }
}