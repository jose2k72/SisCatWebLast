using Contracts;
using Dapper;
using Entities.NonPersistentTypes;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class PropertiesServices: ServiceBase<myTypes.clsEncontradas>, IPropertiesServices
    {
        public PropertiesServices(string? connectionString): base(connectionString)
        {
        }

        /// <summary>
        /// Construye el filtro SQL dinámicamente basado en los parámetros proporcionados.
        /// </summary>
        /// <param name="direccion">Dirección de la propiedad.</param>
        /// <param name="annoFiscalInicial">Año fiscal inicial.</param>
        /// <param name="annoFiscalFinal">Año fiscal final.</param>
        /// <param name="distrito">Distrito de la propiedad.</param>
        /// <param name="barrio">Barrio de la propiedad.</param>
        /// <param name="manzana">Manzana de la propiedad.</param>
        /// <param name="userId">ID del usuario.</param>
        /// <returns> Una cadena que representa el filtro SQL y un objeto DynamicParameters con los valores de los parámetros.</returns>
        private (string, DynamicParameters) BuildSqlFilter(string? direccion, int? annoFiscalInicial, int? annoFiscalFinal, int? distrito, int? barrio, int? manzana, string? userId)
        {
            var parameters = new DynamicParameters();
            var conditions = new List<string>();

            if (!string.IsNullOrEmpty(direccion))
            {
                conditions.Add("P.Direccion_comun LIKE @Direccion");
                parameters.Add("@Direccion", direccion);
            }

            if (annoFiscalInicial.HasValue && annoFiscalFinal.HasValue && annoFiscalFinal != annoFiscalInicial)
            {
                conditions.Add("P.AnnoFiscal BETWEEN @AnnoFiscalInicial AND @AnnoFiscalFinal");
                parameters.Add("@AnnoFiscalInicial", annoFiscalInicial.Value);
                parameters.Add("@AnnoFiscalFinal", annoFiscalFinal.Value);
            } else if (annoFiscalInicial.HasValue) {
                conditions.Add("P.AnnoFiscal = @AnnoFiscalInicial");
                parameters.Add("@AnnoFiscalInicial", annoFiscalInicial.Value);
            }

            if (distrito.HasValue)
            {
                conditions.Add("P.Distrito = @Distrito");
                parameters.Add("@Distrito", distrito.Value);
            }

            if (barrio.HasValue)
            {
                conditions.Add("P.IdBarrio = @Barrio");
                parameters.Add("@Barrio", barrio.Value);
            }

            if (manzana.HasValue)
            {
                conditions.Add("P.IdManzana = @Manzana");
                parameters.Add("@Manzana", manzana.Value);
            }

            var sqlFilter = string.Join(" AND ", conditions);
            return (sqlFilter, parameters);
        }

        public async Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedades(string? direccion, int? annoFiscalInicial, int? annoFiscalFinal, int? distrito, int? barrio, int? manzana, string? userId)
        {
            try
            {
                // Construir la consulta SQL dinámicamente basada en los parámetros proporcionados.
                var (sqlFilter, parameters) = BuildSqlFilter(direccion, annoFiscalInicial, annoFiscalFinal, distrito, barrio, manzana, userId);

                // Consulta SQL para buscar propiedades.
                string sqlStmt = $@"
            SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.AnnoFiscal, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.NAP
                , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente
            FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO 
            WHERE {sqlFilter}";

                // Ejecutar la consulta y obtener los resultados.
                IEnumerable<myTypes.clsEncontradas>? result = await this.ExecuteQueryAsync(sqlStmt, parameters);

                return result;
            }
            catch (Exception ex)
            {
                // TODO: Agregar log de errores de miscelaneous
                // Log.Error($"Error al buscar propiedades: {ex.Message}");
                Console.WriteLine($"Error al buscar propiedades: {ex.Message}");
                return null;
            }
        }

  /*      public async Task<PaginatedResult<myTypes.clsEncontradas>> GetPaginatedData(int pageSize, int pageNumber)
        {
            var offset = (pageNumber - 1) * pageSize;
            var sql = $@"
                PAGINATED QUERIES
                ORDER BY Id
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY";

            return await ExecuteDbAction<PaginatedResult<myTypes.clsEncontradas>> (async conn =>
            {
                var multi = await conn.QueryMultipleAsync(sql, new { Offset = offset, PageSize = pageSize });
                var totalRowCount = multi.Read<int>().Single();
                var rows = multi.Read<myTypes.clsEncontradas>().ToList();

                var result = new PaginatedResult<myTypes.clsEncontradas>
                {
                    TotalRowCount = totalRowCount,
                    Rows = rows
                };

                return result;
            });
        }*/
    }
}
