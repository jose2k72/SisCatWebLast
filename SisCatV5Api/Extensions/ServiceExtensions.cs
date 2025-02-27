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

        public static void ConfigureCacheService(this IServiceCollection services)
        {
            services.AddSingleton<ICacheService, CacheService>();
        }

        public static void ConfigureLogger(this IServiceCollection services)
        {
            services.AddSingleton(Log.Logger);
        }
    }
}
