using Contracts;
using Entities.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class TestService: ServiceBase<PD_Propiedades>, ITestServcie
    {
        public TestService(string? connectionString): base(connectionString)
        {
        }

        public async Task<IEnumerable<PD_Propiedades>> GetTestSearch()
        {
            IEnumerable<PD_Propiedades>? result;
            try
            {
                result = await this.ExecuteQueryAsync("SELECT TOP 10 * FROM PD_Propiedades", null);
                return result;
            }
            catch (Exception ex)
            {
                // Maneja las excepciones adecuadamente
                Console.WriteLine($"Error: {ex.Message}");
                return new List<PD_Propiedades>();
            }
        }
    }
}
