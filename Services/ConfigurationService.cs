using Entities.NonPersistentTypes;
using Microsoft.Data.SqlClient;
using Dapper;
using Contracts;

namespace Services
{

    public class ConfigurationService : IConfigurationService
    {
        private readonly string _connectionString;

        public ConfigurationService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<myTypes.cls_Configuracion?> GetConfigurationAsync(string? userId = null)
        {
            try
            {
                using var sqlConnection = new SqlConnection(_connectionString);
                await sqlConnection.OpenAsync();
                
                var result = await sqlConnection.QueryFirstOrDefaultAsync<dynamic>(
                    "SELECT * FROM SCN5_CONFIG");
                
                var config = GlobalUserContext.GetCurrentConfig();
                
                if (result != null)
                {
                    config.annoFiscal = result.ANNO_FISCAL;
                    config.dbVersion = result.DB_VERSION?.ToString();
                    config.webVersion = result.WEB_VERSION?.ToString();
                }

                // Por ahora siempre Admin (como solicita tu jefe)
                config.userName = "Admin";
                config.userPermissions = myTypes.SisCatPermisos.Admin;
                config.isAuthenticated = true;

                return config;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener configuración: {ex.Message}", ex);
            }
        }

        public myTypes.cls_Configuracion GetCurrentConfiguration()
        {
            return GlobalUserContext.GetCurrentConfig();
        }
    }
}