using Contracts;
using Entities.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Nomenclators
{
    public class GlobalFilters : INomenclators
    {
        private readonly string? _connectionString;
        private readonly ILogger _logger;

        public GlobalFilters(IConfiguration configuration, ILogger<GlobalFilters> logger)
        {
            _connectionString = configuration.GetConnectionString("SQLDB");
            _logger = logger;
        }
        public async Task<IEnumerable<MZ_Manzanas>> GetBlocks()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                var result = await connection.QueryAsync<MZ_Manzanas>("SELECT * FROM MZ_Manzanas");
                await connection.CloseAsync();
                return result;
            } catch (Exception ex)  {
                // MiscelaneousQueries.write2SisCatLog("GetBlocks", string.Format(@"Falló al leer barrios. Error {0}", ex.Message), userId);
                //Console.WriteLine($"GetBlocks - Falló al leer barrios. Error {ex.Message}");
                _logger.LogError($"GetBlocks - Falló al leer barrios. Error {ex.InToString(deepSearch: true, includeStackTrace: true)}");
                //_logger.LogError($"CSTR: {_connectionString}");
                return null;
            }

        }

        public async Task<IEnumerable<MZ_Barrios>> GetNeighborhoods()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                var result = await connection.QueryAsync<MZ_Barrios>("SELECT * FROM MZ_Barrios");
                await connection.CloseAsync();
                return result;
            }
            catch (Exception ex)
            {
                // MiscelaneousQueries.write2SisCatLog("GetNeighborhood", string.Format(@"Falló al leer barrios. Error {0}", ex.Message), userId);
                //Console.WriteLine($@"GetNeighborhood - Falló al leer barrios. Error {ex.Message}");
                _logger.LogError($"GetNeighborhood - Falló al leer barrios. Error {ex.InToString(deepSearch: true, includeStackTrace: true)}");
                _logger.LogError($"CSTR: {_connectionString}");
                return null;
            }
        }

        public async Task<IEnumerable<REF_EstadoPropiedad>> GetStates()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                var result = await connection.QueryAsync<REF_EstadoPropiedad>("SELECT * FROM REF_EstadoPropiedad");
                await connection.CloseAsync();
                return result;
            }
            catch (Exception ex)
            {
                // MiscelaneousQueries.write2SisCatLog("GetStates", string.Format(@"Falló al leer barrios. Error {0}", ex.Message), userId);
                //Console.WriteLine($@"GetStates - Falló al leer barrios. Error {ex.Message}");
                _logger.LogError($"GetNeighborhood - Falló al leer barrios. Error {ex.InToString(deepSearch: true, includeStackTrace: true)}");
                _logger.LogError($"CSTR: {_connectionString}");
                return null;
            }
        }
    }
}
