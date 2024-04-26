using Contracts;
using Entities.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.Extensions.Configuration;

namespace Nomenclators
{
    public class GlobalFilters : INomenclators
    {
        private readonly string? _connectionString;

        public GlobalFilters(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("SQLDB");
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
                return null;
            }
        }
    }
}
