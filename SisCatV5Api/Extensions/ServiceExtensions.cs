using Contracts;
using Services;
using Nomenclators;
using Cache;
using Serilog;

namespace SisCatV5Api.Extensions
{
    public static class ServiceExtensions
    {
        public static void ConfigureCors(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy",
                    builder => builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader());
            });
        }

        public static void ConfigureIISIntegration(this IServiceCollection services)
        {
            services.Configure<IISOptions>(options =>
            {
                options.AutomaticAuthentication = false;
            });

            services.Configure<IISServerOptions>(options =>
            {
                options.AutomaticAuthentication = false;
            });
        }

        public static void ConfigureServiceWrapper(this IServiceCollection services)
        {
            services.AddScoped<IQueriesWrapper, QueriesWrapper>();
        }

        public static void ConfigureNomenclators(this IServiceCollection services)
        {
            services.AddScoped<INomenclators, GlobalFilters>();
        }

        public static void ConfigureLogger(this IServiceCollection services)
        {
            services.AddSingleton(Log.Logger);
        }

        public static void ConfigureGlobalUserContext(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IConfigurationService, ConfigurationService>(builder =>
            {
                var connectionString = configuration.GetConnectionString("SQLDB");
                return new ConfigurationService(connectionString!);
            });
        }
    }
}
