using Contracts;
using Dapper;
using Entities.NonPersistentTypes;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class PropertiesQueries: QueriesBase<myTypes.clsEncontradas>, IPropertiesQueries
    {
        private readonly ILogger _logger;

        public PropertiesQueries(string? connectionString, ILogger logger)
            : base(connectionString)
        {
            _logger = logger;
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
            var (sqlFilter, parameters) = BuildSqlFilter(direccion, annoFiscalInicial, annoFiscalFinal, distrito, barrio, manzana, userId);

            // Consulta SQL para buscar propiedades.
            string sqlQuery = $@"
            SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.AnnoFiscal, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.NAP
                , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente
            FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO 
            WHERE {sqlFilter}";

            IEnumerable<myTypes.clsEncontradas>? result = await this.ExecuteQueryAsync(sqlQuery, parameters);

            return result;
        }

        public async Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedadesPorLtnId(string? ltnids, int aInicial, int aFinal, string? userId)
        {
            if (string.IsNullOrEmpty(ltnids)) return null;

            var sqlQuery = string.Format(@"
                        SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.AnnoFiscal
                            , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente
                            , P.LtnId
                        FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO 
                        WHERE P.LtnId IN {0} AND P.AnnoFiscal BETWEEN {1} AND {2} AND EsIndemnizacion = 0 "
            , ltnids, aInicial, aFinal);

            IEnumerable<myTypes.clsEncontradas>? result = await this.ExecuteQueryAsync(sqlQuery, null);

            return result;
        }

        public async Task<IEnumerable<myTypes.clsEncontradas>> LikeSearchPropiedad(
           //Codigos a buscar
           string? siscat, string? siscat4, string? MP, string? NC, string? NAP, string? direccion
           //Condiciones de filtro para delimitar espacio de busqueda
           , int? annoFiscalInicial, int? annoFiscalFinal, int? distrito, int? barrio
           // para bitacora y permisos
           , string? userId)
        {
            //Preparando la consulta. Cuando un item no es nulo se construye la consulta SQL que le corresponde 
            string sqlSearch = string.Empty;
            string sqlFilter = string.Empty;

            // Condicines de filtrado. Delimita espacio de busqueda y pueden combinarse todos
            if (distrito != null) sqlFilter += string.Format(@" Distrito = {0}", distrito);
            if (barrio != null) sqlFilter += string.Format(@" AND IdBarrio = {0}", barrio);

            if (annoFiscalInicial != null && annoFiscalFinal != null) sqlFilter += string.Format(@" AND AnnoFiscal BETWEEN {0} AND {1}", annoFiscalInicial, annoFiscalFinal);
            else if (annoFiscalInicial != null) sqlFilter += string.Format(@" AND AnnoFiscal = {0}", annoFiscalInicial);
            //else //anno final solo no tiene sentido , se ignora

            if (!string.IsNullOrEmpty(sqlFilter))
            {
                if (sqlFilter.Substring(0, 4) == " AND") sqlFilter = sqlFilter.Substring(4, sqlFilter.Length - 4);
            }

            // Criterios de busqueda de propiedad
            // Si se suministra un siscat, el resto no importa, es unico y representa a la propiedad
            if (siscat != null) sqlSearch = string.Format(@" CodigoSisCat LIKE '%{0}%'", siscat);
            else if (siscat4 != null)
            {
                // Si se busca por siscat4, tambien pudiera combinarse con alguno de los ineter o el nap, por inconsistencias historicas no se garantiza unicidad
                sqlSearch = string.Format(@" CodigoSisCat_SCN4 LIKE '%{0}%'", siscat4);
                if (MP != null) sqlSearch += string.Format(@" AND MPIneter LIKE '%{0}%'", MP);
                else if (NC != null) sqlSearch += string.Format(@" AND NCIneter LIKE '%{0}%'", NC);
                else if (NAP != null) sqlSearch += string.Format(@" AND NAP LIKE '%{0}%'", NAP);
            }
            else if (NC != null)
            {
                //dada la supuesta unicidad del NC se buscaria solo, sin NAP ni MP
                sqlSearch = string.Format(@" NCIneter LIKE '%{0}%'", NC);
            }
            else if (MP != null)
            {
                //dada la supuesta unicidad del MP se buscaria solo, sin NAP ni MP
                sqlSearch = string.Format(@" MPIneter LIKE '%{0}%'", MP);
            }
            else if (NAP != null)
            {
                //dada la supuesta unicidad del NC se buscaria solo, sin NAP ni MP
                sqlSearch = string.Format(@" NAP LIKE '%{0}%'", NAP);
            }
            else;
            // El tratamiento de la direccion puede ser mas sofisticado, por ejemplo buscando palabras aisladas y no todo con un LIKE
            // pero esperemos a presentarlo a los de ventanilla para pasar ese trabajo (YAGNI)

            sqlSearch += (direccion == null ? "" : string.Format(@" AND  Direccion_comun LIKE '%{0}%' ", direccion));

            //Si se permite combinar codigos con direccion, puede sobrar AND inicial cuando no hay codigos
            if (!string.IsNullOrEmpty(sqlSearch))
            {
                if (sqlSearch.Substring(0, 4) == " AND") sqlSearch = sqlSearch.Substring(4, sqlSearch.Length - 4);
            }

            var sqlStmt = string.Format(@" ({0}) AND ({1})", sqlFilter, sqlSearch);
            // Removing leading or tailing ANDs
            if (sqlStmt.Substring(0, 4) == " AND") sqlStmt = sqlStmt.Substring(4, sqlStmt.Length - 4);
            if (sqlStmt.Substring(sqlStmt.Length - 4, 4) == " AND") sqlStmt = sqlStmt.Substring(0, sqlStmt.Length - 4);
            if (string.IsNullOrEmpty(sqlStmt)) return null;

            sqlStmt = string.Format(@"
                            SELECT P.Id, P.CodigoSisCat, P.AnnoFiscal, P.CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.NAP, (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado), C.PROPIETARIO
                            FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO 
                            WHERE {0}", sqlStmt);

            IEnumerable<myTypes.clsEncontradas>? result = await this.ExecuteQueryAsync(sqlStmt, null);

            return result;
        }

        public async Task<myTypes.clsPreviewPropiedad>? GetPropiedadPreview(int id, string? userId)
        {
            try
            {
                myTypes.clsPreviewPropiedad? result = null;
             
                    var sqlQuery = string.Format(
                        @"SELECT P.Id, P.CodigoSisCat, P.AnnoFiscal, P.CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.NAP
                            , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado
                            , C.PROPIETARIO AS NombreContribuyente, CONVERT(VARCHAR(36), C.IDPROPIETARIO) AS IdentificacionContribuyente, P.Direccion_Comun
                            , (SELECT B.Nombre FROM MZ_Barrios B WHERE B.Id = P.IdBarrio) AS NombreBarrioSector
                            , (SELECT B.CodigoSisCat FROM MZ_Manzanas B WHERE B.Id = P.IdManzana) AS Manzana
        	                , (CASE WHEN DT.CalcularxLegal = 1 THEN DT.Superficie_Legal ELSE Superficie_Cartografica END) AS SuperficieTerreno
        	                , (SELECT SUM(E.SuperficieConstruida) FROM ED_Edificaciones E WHERE E.IdPropiedad = P.Id) AS SuperficieEdificada
        	                , I.IBI, I.Valor_Catastral* 0.8 * 0.01 AS IBIPotencial, I.Valor_Catastral AS ValorCatastral
                            , ISNULL(D.DEUDA+D.MULTA, -1) AS DeudaTotal
        	                , (SELECT Siglas FROM REF_Exenciones_Propiedad_335 RX WHERE RX.Id = X.Ref_Beneficio) AS ExencionAplicada
                        FROM PD_Propiedades P
                            INNER JOIN PD_DatosTerreno DT ON DT.IdPropiedad = P.ID
                            LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO
                            LEFT OUTER JOIN PD_ExencionesTributarias X ON X.IdPropiedad = P.ID
                            LEFT OUTER JOIN VCALC_IBI I ON I.IdPropiedad = P.ID
                            LEFT OUTER JOIN SUAM.V_IBI_DEUDAS D ON D.CodigoSisCat = P.CodigoSisCat COLLATE SQL_Latin1_General_CP1_CI_AI AND D.AnnoFiscal = P.AnnoFiscal 
                        WHERE P.Id = {0}", id);
                Console.WriteLine(sqlQuery);
               
                return await this.ExecuteQueryFirstAsync<myTypes.clsPreviewPropiedad>(sqlQuery, null);
            }
            catch (Exception ex)
            {
                // MiscelaneousQueries.write2SisCatLog("GetPropiedadPreview", string.Format(@"Falló al leer datos resumen de propiedad {0}. Error {1}", id, ex.Message), userId.ToString());
                _logger.LogError($"GetPropiedadPreview - Error {ex.InToString(deepSearch: true, includeStackTrace: true)}");
                return null;
            }
        }

        public async Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedadPorContribuyente(string? nombre, string? identificacion, int? annoFiscalInicial, int? annoFiscalFinal, int? estado, string? userId)
        {
            //Preparando la consulta. Cuando un item no es nulo se construye la consulta SQL que le corresponde 
            string sqlSearch = string.Empty;
            string sqlFilter = string.Empty;

            // Condicines de filtrado. Delimita espacio de busqueda y pueden combinarse todos
            if (estado != null) { sqlFilter += string.Format(@" REF_Estado = {0}", estado); }
            if (annoFiscalInicial != null && annoFiscalFinal != null && annoFiscalInicial != annoFiscalFinal)
            {
                sqlFilter += string.Format(@" AND AnnoFiscal BETWEEN {0} AND {1}", annoFiscalInicial, annoFiscalFinal);
            }
            else if (annoFiscalInicial != null) { sqlFilter += string.Format(@" AND AnnoFiscal = {0}", annoFiscalInicial); }
            //else //anno final solo no tiene sentido , se ignora

            if (!string.IsNullOrEmpty(sqlFilter))
            {
                if (sqlFilter.Substring(0, 4) == " AND") sqlFilter = sqlFilter.Substring(4, sqlFilter.Length - 4);
            }

            // Criterios de busqueda de propiedad por contribuyente
            // Si se suministra un id el nombre es irrelevante
            if (identificacion != null) sqlSearch = string.Format(@" c.Identificacion = '{0}'", identificacion);
            else if (nombre != null) sqlSearch = string.Format(@" C.PROPIETARIO LIKE'%{0}%'", nombre);

            if (string.IsNullOrEmpty(sqlSearch)) return null; //Criterio de busqueda obligatorio, filytos no
            try
            {
                sqlFilter = (!string.IsNullOrEmpty(sqlFilter) ? string.Format(@" AND {0}", sqlFilter) : string.Empty);
                var sqlStmt = string.Format(@" {0} {1}", sqlSearch, sqlFilter);
                // Removing leading or tailing ANDs
                if (sqlStmt.Substring(0, 4) == " AND") sqlStmt = sqlStmt.Substring(4, sqlStmt.Length - 4);
                if (sqlStmt.Substring(sqlStmt.Length - 4, 4) == " AND") sqlStmt = sqlStmt.Substring(0, sqlStmt.Length - 4);
                if (string.IsNullOrEmpty(sqlStmt)) return null;

                sqlStmt = string.Format(@"
                            SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.AnnoFiscal, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.NAP
                                , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente
                            FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO 
                            WHERE {0}", sqlStmt);

                IEnumerable<myTypes.clsEncontradas>? result = await this.ExecuteQueryAsync(sqlStmt, null);


                return result;
            }
            catch (Exception ex)
            {
                // MiscelaneousQueries.write2SisCatLog("GetPropiedadPreview", string.Format(@"Falló al leer datos resumen de propiedad {0}. Error {1}", id, ex.Message), userId.ToString());
                _logger.LogError($"SearchPropiedadPorContribuyente - Error {ex.InToString(deepSearch: true, includeStackTrace: true)}");
                return null;
            }
        }

        public async Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedadPorPropietario(string? nombre, string? identificacion, int? annoFiscalInicial, int? annoFiscalFinal, int? estado, string? userId)
        {
            //Preparando la consulta. Cuando un item no es nulo se construye la consulta SQL que le corresponde 
            string sqlSearch = string.Empty;
            string sqlFilter = string.Empty;

            // Condicines de filtrado. Delimita espacio de busqueda y pueden combinarse todos
            if (estado != null) { sqlFilter += string.Format(@" REF_Estado = {0}", estado); }
            if (annoFiscalInicial != null && annoFiscalFinal != null && annoFiscalInicial != annoFiscalFinal)
            {
                sqlFilter += string.Format(@" AND AnnoFiscal BETWEEN {0} AND {1}", annoFiscalInicial, annoFiscalFinal);
            }
            else if (annoFiscalInicial != null) { sqlFilter += string.Format(@" AND AnnoFiscal = {0}", annoFiscalInicial); }
            //else //anno final solo no tiene sentido , se ignora

            if (!string.IsNullOrEmpty(sqlFilter))
            {
                if (sqlFilter.Substring(0, 4) == " AND") sqlFilter = sqlFilter.Substring(4, sqlFilter.Length - 4);
            }

            // Criterios de busqueda de propiedad por contribuyente
            // Si se suministra un id el nombre es irrelevante
            if (identificacion != null) sqlSearch = string.Format(@" c.Identificacion = '{0}'", identificacion);
            else if (nombre != null) sqlSearch = string.Format(@" C.PROPIETARIO LIKE'%{0}%'", nombre);

            if (string.IsNullOrEmpty(sqlSearch)) return null; //Criterio de busqueda obligatorio, filytos no
            try
            {
                sqlFilter = (!string.IsNullOrEmpty(sqlFilter) ? string.Format(@" AND {0}", sqlFilter) : string.Empty);
                var sqlStmt = string.Format(@" {0} {1}", sqlSearch, sqlFilter);
                // Removing leading or tailing ANDs
                if (sqlStmt.Substring(0, 4) == " AND") sqlStmt = sqlStmt.Substring(4, sqlStmt.Length - 4);
                if (sqlStmt.Substring(sqlStmt.Length - 4, 4) == " AND") sqlStmt = sqlStmt.Substring(0, sqlStmt.Length - 4);
                if (string.IsNullOrEmpty(sqlStmt)) return null;

                sqlStmt = string.Format(@"
                            SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.AnnoFiscal, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.NAP
                                , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente, c.Cedula
                            FROM PD_Propiedades P 
	                            LEFT OUTER JOIN LNK_Propiedades_Propietarios LNK ON LNK.IdPropiedad = P.Id
	                            LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON LNK.IdPropietario = C.IDPROPIETARIO  
                            WHERE {0}", sqlStmt);

                IEnumerable<myTypes.clsEncontradas>? result = await this.ExecuteQueryAsync(sqlStmt, null);


                return result;
            }
            catch (Exception ex)
            {
                // MiscelaneousQueries.write2SisCatLog("GetPropiedadPreview", string.Format(@"Falló al leer datos resumen de propiedad {0}. Error {1}", id, ex.Message), userId.ToString());
                _logger.LogError($"SearchPropiedadPorPropietario - Error {ex.InToString(deepSearch: true, includeStackTrace: true)}");
                return null;
            }
        }

        public async Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedadPorContribyenteORPropietario(string? nombre, string? identificacion, int? annoFiscalInicial, int? annoFiscalFinal, int? estado, string? userId)
        {
            //Preparando la consulta. Cuando un item no es nulo se construye la consulta SQL que le corresponde 
            string sqlSearch = string.Empty;
            string sqlFilter = string.Empty;

            // Condicines de filtrado. Delimita espacio de busqueda y pueden combinarse todos
            if (estado != null) { sqlFilter += string.Format(@" REF_Estado = {0}", estado); }
            if (annoFiscalInicial != null && annoFiscalFinal != null && annoFiscalInicial != annoFiscalFinal)
            {
                sqlFilter += string.Format(@" AND AnnoFiscal BETWEEN {0} AND {1}", annoFiscalInicial, annoFiscalFinal);
            }
            else if (annoFiscalInicial != null) { sqlFilter += string.Format(@" AND AnnoFiscal = {0}", annoFiscalInicial); }
            //else //anno final solo no tiene sentido , se ignora

            if (!string.IsNullOrEmpty(sqlFilter))
            {
                if (sqlFilter.Substring(0, 4) == " AND") sqlFilter = sqlFilter.Substring(4, sqlFilter.Length - 4);
            }

            // Criterios de busqueda de propiedad por contribuyente
            // Si se suministra un id el nombre es irrelevante
            if (identificacion != null) sqlSearch = string.Format(@" c.Identificacion = '{0}'", identificacion);
            else if (nombre != null) sqlSearch = string.Format(@" C.PROPIETARIO LIKE'%{0}%'", nombre);

            if (string.IsNullOrEmpty(sqlSearch)) return null; //Criterio de busqueda obligatorio, filytos no
            try
            {
                sqlFilter = (!string.IsNullOrEmpty(sqlFilter) ? string.Format(@" AND {0}", sqlFilter) : string.Empty);
                var sqlWhere = string.Format(@" {0} {1}", sqlSearch, sqlFilter);
                // Removing leading or tailing ANDs
                if (sqlWhere.Substring(0, 4) == " AND") sqlWhere = sqlWhere.Substring(4, sqlWhere.Length - 4);
                if (sqlWhere.Substring(sqlWhere.Length - 4, 4) == " AND") sqlWhere = sqlWhere.Substring(0, sqlWhere.Length - 4);
                if (string.IsNullOrEmpty(sqlWhere)) return null;

                var sqlStmt = string.Format(@"
                        SELECT U.*
                        FROM (SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.AnnoFiscal, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.NAP
                                , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente, c.Cedula
                              FROM PD_Propiedades P
                                    LEFT OUTER JOIN LNK_Propiedades_Propietarios LNK ON LNK.IdPropiedad = P.Id
                                    LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON LNK.IdPropietario = C.IDPROPIETARIO
                              WHERE {0}
                              UNION
                              SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.NAP
        		                , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente, c.Cedula
                              FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO
                              WHERE {0}) U", sqlWhere);

                IEnumerable<myTypes.clsEncontradas>? result = await this.ExecuteQueryAsync(sqlStmt, null);


                return result;
            }
            catch (Exception ex)
            {
                // MiscelaneousQueries.write2SisCatLog("GetPropiedadPreview", string.Format(@"Falló al leer datos resumen de propiedad {0}. Error {1}", id, ex.Message), userId.ToString());
                _logger.LogError($"SearchPropiedadPorContribyenteORPropietario - Error {ex.InToString(deepSearch: true, includeStackTrace: true)}");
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
