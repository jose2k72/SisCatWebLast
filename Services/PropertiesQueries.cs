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
    public class PropertiesQueries : QueriesBase<myTypes.clsEncontradas>, IPropertiesQueries
    {
        private readonly ILogger _logger;

        public PropertiesQueries(string? connectionString, ILogger logger)
            : base(connectionString)
        {
            _logger = logger;
        }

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
            }
            else if (annoFiscalInicial.HasValue)
            {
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

            string sqlQuery = $@"
            SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.AnnoFiscal, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.NAP
                , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente
            FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO 
            WHERE {sqlFilter}";

            return await this.ExecuteQueryAsync(sqlQuery, parameters);
        }

        public async Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedadesPorLtnId(string? ltnids, int aInicial, int aFinal, string? userId)
        {
            if (string.IsNullOrEmpty(ltnids)) return null;

            var sqlQuery = string.Format(@"
                        SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.AnnoFiscal
                            , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente
                            , P.LtnId
                        FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO 
                        WHERE P.LtnId IN {0} AND P.AnnoFiscal BETWEEN {1} AND {2} AND EsIndemnizacion = 0"
            , ltnids, aInicial, aFinal);

            return await this.ExecuteQueryAsync(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsEncontradas>> LikeSearchPropiedad(
           string? siscat, string? siscat4, string? MP, string? NC, string? NAP, string? direccion,
           int? annoFiscalInicial, int? annoFiscalFinal, int? distrito, int? barrio,
           string? userId)
        {
            string sqlSearch = string.Empty;
            string sqlFilter = string.Empty;

            if (distrito != null) sqlFilter += string.Format(@" Distrito = {0}", distrito);
            if (barrio != null) sqlFilter += string.Format(@" AND IdBarrio = {0}", barrio);

            if (annoFiscalInicial != null && annoFiscalFinal != null) sqlFilter += string.Format(@" AND AnnoFiscal BETWEEN {0} AND {1}", annoFiscalInicial, annoFiscalFinal);
            else if (annoFiscalInicial != null) sqlFilter += string.Format(@" AND AnnoFiscal = {0}", annoFiscalInicial);

            if (!string.IsNullOrEmpty(sqlFilter))
            {
                if (sqlFilter.Substring(0, 4) == " AND") sqlFilter = sqlFilter.Substring(4, sqlFilter.Length - 4);
            }

            if (siscat != null) sqlSearch = string.Format(@" CodigoSisCat LIKE '%{0}%'", siscat);
            else if (siscat4 != null)
            {
                sqlSearch = string.Format(@" CodigoSisCat_SCN4 LIKE '%{0}%'", siscat4);
                if (MP != null) sqlSearch += string.Format(@" AND MPIneter LIKE '%{0}%'", MP);
                else if (NC != null) sqlSearch += string.Format(@" AND NCIneter LIKE '%{0}%'", NC);
                else if (NAP != null) sqlSearch += string.Format(@" AND NAP LIKE '%{0}%'", NAP);
            }
            else if (NC != null)
            {
                sqlSearch = string.Format(@" NCIneter LIKE '%{0}%'", NC);
            }
            else if (MP != null)
            {
                sqlSearch = string.Format(@" MPIneter LIKE '%{0}%'", MP);
            }
            else if (NAP != null)
            {
                sqlSearch = string.Format(@" NAP LIKE '%{0}%'", NAP);
            }

            sqlSearch += (direccion == null ? "" : string.Format(@" AND  Direccion_comun LIKE '%{0}%' ", direccion));

            if (!string.IsNullOrEmpty(sqlSearch))
            {
                if (sqlSearch.Substring(0, 4) == " AND") sqlSearch = sqlSearch.Substring(4, sqlSearch.Length - 4);
            }

            var sqlStmt = string.Format(@" ({0}) AND ({1})", sqlFilter, sqlSearch);
            if (sqlStmt.Substring(0, 4) == " AND") sqlStmt = sqlStmt.Substring(4, sqlStmt.Length - 4);
            if (sqlStmt.Substring(sqlStmt.Length - 4, 4) == " AND") sqlStmt = sqlStmt.Substring(0, sqlStmt.Length - 4);
            if (string.IsNullOrEmpty(sqlStmt)) return null;

            sqlStmt = string.Format(@"
                            SELECT P.Id, P.CodigoSisCat, P.AnnoFiscal, P.CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.NAP, (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado), C.PROPIETARIO
                            FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO 
                            WHERE {0}", sqlStmt);

            return await this.ExecuteQueryAsync(sqlStmt, null);
        }

        public async Task<myTypes.clsPreviewPropiedad>? GetPropiedadPreview(int id, string? userId)
        {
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

        public async Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedadPorContribuyente(Guid idContrib, int aInicial, int aFinal, string? userId)
        {
            var sqlStmt = string.Format(@"
                        SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.AnnoFiscal
                            , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente
                            , P.LtnId
                        FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO 
                        WHERE P.idContribuyente = '{0}' AND P.AnnoFiscal BETWEEN {1} AND {2} AND EsIndemnizacion = 0 ", idContrib, aInicial, aFinal);

            return await this.ExecuteQueryAsync(sqlStmt, null);
        }

        public async Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedadPorPropietario(Guid idPropiet, int aInicial, int aFinal, string? userId)
        {
            var sqlStmt = string.Format(@"
                        SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.AnnoFiscal
                            , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente
                            , P.LtnId
                        FROM PD_Propiedades P 
                            INNER JOIN LNK_Propiedades_Propietarios LNK ON LNK.IdPropiedad = P.Id
                            INNER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON LNK.IdPropietario = C.IDPROPIETARIO 
                        WHERE LNK.IdPropietario = '{0}' AND P.AnnoFiscal BETWEEN {1} AND {2} AND EsIndemnizacion = 0 ", idPropiet, aInicial, aFinal);

            return await this.ExecuteQueryAsync(sqlStmt, null);
        }

        public async Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedadPorContribyenteORPropietario(string? nombre, string? identificacion, int? annoFiscalInicial, int? annoFiscalFinal, int? estado, string? userId)
        {
            //Preparando la consulta. Cuando un item no es nulo se construye la consulta SQL que le corresponde 
            string sqlSearch = string.Empty;
            string sqlFilter = " ISNULL(EsIndemnizacion, 0) = 0 ";

            // Condiciones de filtrado. Delimita espacio de busqueda y pueden combinarse todos
            if (estado != null) { sqlFilter += string.Format(@" AND P.REF_Estado = {0}", estado); }
            if (annoFiscalInicial != null && annoFiscalFinal != null && annoFiscalInicial != annoFiscalFinal)
            {
                sqlFilter += string.Format(@" AND P.AnnoFiscal BETWEEN {0} AND {1}", annoFiscalInicial, annoFiscalFinal);
            }
            else if (annoFiscalInicial != null) { sqlFilter += string.Format(@" AND P.AnnoFiscal = {0}", annoFiscalInicial); }
            //else //anno final solo no tiene sentido , se ignora

            if (!string.IsNullOrEmpty(sqlFilter))
            {
                if (sqlFilter.Substring(0, 4) == " AND") sqlFilter = sqlFilter.Substring(4, sqlFilter.Length - 4);
            }

            // Criterios de busqueda de propiedad por contribuyente
            // Si se suministra un id el nombre es irrelevante
            // si el ID es menor de 14 caracteres se hace con LIKE
            if (identificacion != null)
            {
                identificacion = identificacion.Replace("-", "").Trim();
                sqlSearch = (identificacion.Length == 14 ? string.Format(@" C.Identificacion = '{0}'", identificacion) :
                                                            string.Format(@" C.Identificacion LIKE '%{0}%'", identificacion));
            }
            else if (nombre != null) sqlSearch = string.Format(@" C.PROPIETARIO LIKE'%{0}%'", nombre);

            if (string.IsNullOrEmpty(sqlSearch)) return null; //Criterio de busqueda obligatorio, filytos no

            sqlFilter = (!string.IsNullOrEmpty(sqlFilter) ? string.Format(@" AND {0}", sqlFilter) : string.Empty);
            var sqlWhere = string.Format(@" {0} {1}", sqlSearch, sqlFilter);
            // Removing leading or tailing ANDs
            if (sqlWhere.Substring(0, 4) == " AND") sqlWhere = sqlWhere.Substring(4, sqlWhere.Length - 4);
            if (sqlWhere.Substring(sqlWhere.Length - 4, 4) == " AND") sqlWhere = sqlWhere.Substring(0, sqlWhere.Length - 4);
            if (string.IsNullOrEmpty(sqlWhere)) return null;

            var sqlStmt = string.Format(@"
                            SELECT U.*
                            FROM (SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.AnnoFiscal
                                    , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente
                                    , P.LtnId
                                  FROM PD_Propiedades P
                                        LEFT OUTER JOIN LNK_Propiedades_Propietarios LNK ON LNK.IdPropiedad = P.Id
                                        LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON LNK.IdPropietario = C.IDPROPIETARIO
                                  WHERE {0}
                                  UNION
                                  SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.AnnoFiscal
        		                    , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente
                                    , P.LtnId
                                  FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO
                                  WHERE {0}) U", sqlWhere);
            return await this.ExecuteQueryAsync(sqlStmt, null);
        }
    }
}

