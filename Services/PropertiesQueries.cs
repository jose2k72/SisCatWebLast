using Contracts;
using Dapper;
using Entities.NonPersistentTypes;
using Entities.Parameters;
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
        public PropertiesQueries(string? connectionString)
            : base(connectionString)
        {
        }

        /// <summary>
        /// Construye un filtro SQL para el estado de la propiedad, permitiendo estados simples o agrupados
        /// </summary>
        /// <param name="estado">Estado a filtrar</param>
        /// <param name="eequal">Indica si el filtro es de igualdad (true) o desigualdad (false)</param>
        /// <returns>Cadena SQL con el filtro de estado</returns>
        private string filtroEstado(int? estado, bool eequal = true)
        {
            string aux = string.Empty;
            if (estado == null) return aux;

            if (estado >= 1 && estado <= 7)
                aux = string.Format(@"REF_Estado {0} {1}", (eequal ? "=" : "<>"), estado);
            else if (estado == 8)
                aux = string.Format(@"REF_Estado {0} (1, 4, 5, 6, 7)", (eequal ? "IN" : "NOT IN"));
            else if (estado == 9)
                aux = string.Format(@"REF_Estado {0} (2, 3)", (eequal ? "IN" : "NOT IN"));

            return aux;
        }

        public async Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedadesPorLtnId(string? ltnids, int aInicial, int aFinal, string? userId)
        {
            if (string.IsNullOrEmpty(ltnids)) return [];

            var sqlQuery = string.Format(@"
                            SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.AnnoFiscal
                                , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente
                                , P.LtnId
                            FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO 
                            WHERE P.LtnId IN {0} AND P.AnnoFiscal BETWEEN {1} AND {2} AND EsIndemnizacion = 0"
            , ltnids, aInicial, aFinal);

            return await this.ExecuteQueryAsync(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsEncontradas>> ExactSearchPropiedad(
            //Codigos a buscar 
            string? siscat, string? siscat4, string? MP, string? NC, string? NAP, string? direccion
            //Condiciones de filtro para delimitar espacio de busqueda 
            , int? annoFiscalInicial, int? annoFiscalFinal, int? distrito, int? barrio, int? estado
            // para bitacora y permisos 
            , string? userId)
        {
            //Preparando la consulta. Cuando un item no es nulo se construye la consulta SQL que le corresponde  
            string sqlSearch = string.Empty;
            string sqlFilter = "ISNULL(EsIndemnizacion, 0) = 0 ";

            // Condiciones de filtrado. Delimita espacio de busqueda y pueden combinarse todos 
            if (barrio != null) { sqlFilter += string.Format(@" AND IdBarrio = {0}", barrio); }
            if (annoFiscalInicial != null && annoFiscalFinal != null)
            {
                sqlFilter += string.Format(@" AND AnnoFiscal BETWEEN {0} AND {1}", annoFiscalInicial, annoFiscalFinal);
            }
            else if (annoFiscalInicial != null)
            {
                sqlFilter += string.Format(@" AND AnnoFiscal = {0}", annoFiscalInicial);
            }

            if (!string.IsNullOrEmpty(sqlFilter))
            {
                if (sqlFilter.Substring(0, 4) == " AND") sqlFilter = sqlFilter.Substring(4, sqlFilter.Length - 4);
            }

            // Criterios de busqueda de propiedad 
            // Si se suministra un siscat, el resto no importa, es unico y representa a la propiedad 
            if (!string.IsNullOrEmpty(siscat)) sqlSearch = string.Format(@" CodigoSisCat = '{0}'", siscat);
            else if (!string.IsNullOrEmpty(siscat4))
            {
                // Si se busca por siscat4, tambien pudiera combinarse con alguno de los ineter o el nap, por inconsistencias historicas no se garantiza unicidad 
                sqlSearch = string.Format(@" CodigoSisCat_SCN4 = '{0}'", siscat4);

                if (!string.IsNullOrEmpty(MP)) sqlSearch += string.Format(@" AND MPIneter = '{0}'", MP);
                else if (!string.IsNullOrEmpty(NC)) sqlSearch += string.Format(@" AND NCIneter = '{0}'", NC);
                else if (!string.IsNullOrEmpty(NAP)) sqlSearch += string.Format(@" AND NAP = '{0}'", NAP);
            }
            else if (!string.IsNullOrEmpty(NC))
            {
                //dada la supuesta unicidad del NC se buscaria solo, sin NAP ni MP 
                sqlSearch = string.Format(@" NCIneter = '{0}'", NC);
            }
            else if (!string.IsNullOrEmpty(MP))
            {
                //dada la supuesta unicidad del MP se buscaria solo, sin NAP ni MP 
                sqlSearch = string.Format(@" MPIneter = '{0}'", MP);
            }
            else if (!string.IsNullOrEmpty(NAP))
            {
                //dada la supuesta unicidad del NC se buscaria solo, sin NAP ni MP 
                sqlSearch = string.Format(@" NAP = '{0}'", NAP);
            }
            else; //do nothing, debe haber barrio y/o estado 

            // El tratamiento de la direccion puede ser mas sofisticado, por ejemplo buscando palabras aisladas y no todo con un LIKE 
            // pero esperemos a presentarlo a los de ventanilla para pasar ese trabajo (YAGNI) 
            sqlSearch += (string.IsNullOrEmpty(direccion) ? "" : string.Format(@" AND Direccion_comun LIKE '%{0}%' ", direccion));

            //Filtrar por estado usando la nueva función, si es especificado 
            sqlSearch += (estado == null ? string.Empty : string.Format(@" AND {0} ", filtroEstado(estado, true)));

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
                    SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.AnnoFiscal 
                        , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente 
                        , P.LtnId 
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

            return await this.ExecuteQueryFirstAsync<myTypes.clsPreviewPropiedad>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedadPorContribuyente(
            //contrib a buscar 
            string? nombre, string? identificacion
            //Condiciones de filtro para delimitar espacio de busqueda 
            , int? annoFiscalInicial, int? annoFiscalFinal, int? estado
            // para bitacora y permisos 
            , string? userId)
        {
            //Preparando la consulta. Cuando un item no es nulo se construye la consulta SQL que le corresponde  
            string sqlSearch = string.Empty;
            string sqlFilter = " ISNULL(EsIndemnizacion, 0) = 0 ";

            // Condicines de filtrado. Delimita espacio de busqueda y pueden combinarse todos 
            sqlFilter += (estado == null ? string.Empty : string.Format(@" AND {0} ", filtroEstado(estado, true)));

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
            if (!string.IsNullOrEmpty(identificacion)) sqlSearch = string.Format(@" C.Identificacion = '{0}'", identificacion);
            else if (nombre != null) sqlSearch = string.Format(@" C.PROPIETARIO LIKE'%{0}%'", nombre);

            if (string.IsNullOrEmpty(sqlSearch)) return null; //Criterio de busqueda obligatorio, filytos no 

            sqlFilter = (!string.IsNullOrEmpty(sqlFilter) ? string.Format(@" AND {0}", sqlFilter) : string.Empty);

            var sqlStmt = string.Format(@" {0} {1}", sqlSearch, sqlFilter);

            // Removing leading or tailing ANDs 
            if (sqlStmt.Substring(0, 4) == " AND") sqlStmt = sqlStmt.Substring(4, sqlStmt.Length - 4);
            if (sqlStmt.Substring(sqlStmt.Length - 4, 4) == " AND") sqlStmt = sqlStmt.Substring(0, sqlStmt.Length - 4);
            if (string.IsNullOrEmpty(sqlStmt)) return null;

            sqlStmt = string.Format(@" 
                    SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.AnnoFiscal 
                        , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente 
                        , P.LtnId 
                    FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO  
                    WHERE {0}", sqlStmt);
            return await this.ExecuteQueryAsync(sqlStmt, null);
        }

        public async Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedadPorPropietario(
        //contrib a buscar 
        string? nombre, string? identificacion
        //Condiciones de filtro para delimitar espacio de busqueda 
        , int? annoFiscalInicial, int? annoFiscalFinal, int? estado
        // para bitacora y permisos 
        , string? userId)
        {
            //Preparando la consulta. Cuando un item no es nulo se construye la consulta SQL que le corresponde  
            string sqlSearch = string.Empty;
            string sqlFilter = " ISNULL(EsIndemnizacion, 0) = 0 ";

            // Condicines de filtrado. Delimita espacio de busqueda y pueden combinarse todos 
            sqlFilter += (estado == null ? string.Empty : string.Format(@" AND {0} ", filtroEstado(estado, true)));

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

            sqlFilter = (!string.IsNullOrEmpty(sqlFilter) ? string.Format(@" AND {0}", sqlFilter) : string.Empty);

            var sqlStmt = string.Format(@" {0} {1}", sqlSearch, sqlFilter);

            // Removing leading or tailing ANDs 
            if (sqlStmt.Substring(0, 4) == " AND") sqlStmt = sqlStmt.Substring(4, sqlStmt.Length - 4);

            if (sqlStmt.Substring(sqlStmt.Length - 4, 4) == " AND") sqlStmt = sqlStmt.Substring(0, sqlStmt.Length - 4);

            if (string.IsNullOrEmpty(sqlStmt)) return null;



            sqlStmt = string.Format(@" 
                    SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.AnnoFiscal 
                        , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente 
                        , P.LtnId 
                    FROM PD_Propiedades P  
                    LEFT OUTER JOIN LNK_Propiedades_Propietarios LNK ON LNK.IdPropiedad = P.Id 
                    LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON LNK.IdPropietario = C.IDPROPIETARIO   
                    WHERE {0}", sqlStmt);
            return await this.ExecuteQueryAsync(sqlStmt, null);
        }

        public async Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedadPorContribyenteORPropietario(
            //contrib a buscar
            string? nombre, string? identificacion
            //Condiciones de filtro para delimitar espacio de busqueda
            , int? annoFiscalInicial, int? annoFiscalFinal, int? estado
            // para bitacora y permisos
            , string? userId)
        {
            //Preparando la consulta. Cuando un item no es nulo se construye la consulta SQL que le corresponde 
            string sqlSearch = string.Empty;
            string sqlFilter = " ISNULL(EsIndemnizacion, 0) = 0 ";

            // Condiciones de filtrado. Delimita espacio de busqueda y pueden combinarse todos
            sqlFilter += (estado == null ? string.Empty : string.Format(@" AND {0} ", filtroEstado(estado, true)));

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

        public async Task<IEnumerable<myTypes.clsEncontradas>>? SearchPropiedadPorBarrio(
            int idBarrio, int? aInicial, int aFinal, int? idEstado, string userId)
        {
            var auxSQL = (idEstado == null ? string.Empty : string.Format(@" AND {0}", filtroEstado(idEstado, true)));

            var sqlStmt = string.Format(@" 
                    SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.AnnoFiscal 
                        , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente 
                        , P.LtnId 
                    FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO  
                    WHERE P.IdBarrio = {0} AND P.AnnoFiscal BETWEEN {1} AND {2} AND EsIndemnizacion = 0 {3} ORDER BY CodigoSisCat, Annofiscal"
            , idBarrio, aInicial, aFinal, auxSQL);

            return await this.ExecuteQueryAsync(sqlStmt, null);
        }

        public async Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedadesAvanzado(
            AdvancedFilterCriteria criteria1,
            AdvancedFilterCriteria? criteria2,
            LogicalOperator? logicalOperator,
            int? neighborhoodId,
            int? stateId,
            int? fiscalYearInitial,
            int? fiscalYearFinal,
            string? userId)
        {
            string sqlBase = "";
            string sqlWhere = "";
            string extraFrom = "";
            string sqlFiltro = "ISNULL(P.EsIndemnizacion, 0) = 0";

            // Añadir filtros básicos
            if (neighborhoodId != null) { sqlFiltro += string.Format(@" AND P.IdBarrio = {0}", neighborhoodId); }
            sqlFiltro += (stateId == null ? string.Empty : string.Format(@" AND {0} ", filtroEstado(stateId)));

            if (fiscalYearInitial != null && fiscalYearFinal != null && fiscalYearInitial != fiscalYearFinal)
            {
                sqlFiltro += string.Format(@" AND P.AnnoFiscal BETWEEN {0} AND {1}", fiscalYearInitial, fiscalYearFinal);
            }
            else if (fiscalYearInitial != null)
            {
                sqlFiltro += string.Format(@" AND P.AnnoFiscal = {0}", fiscalYearInitial);
            }

            // Construir la primera parte de la consulta (criteria1)
            string sqlWhere1 = BuildWhereClauseForCriteria(criteria1, out string extraFrom1);
            extraFrom += extraFrom1;

            // Construir la consulta base
            sqlBase = @"SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.AnnoFiscal
                                , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente
                                , P.LtnId
                            FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO";

            // Añadir la segunda parte si existe
            if (criteria2 != null && logicalOperator.HasValue)
            {
                string sqlWhere2 = BuildWhereClauseForCriteria(criteria2, out string extraFrom2);
                extraFrom += extraFrom2;

                string linkOperator = logicalOperator == LogicalOperator.AND ? " AND " : " OR ";
                sqlWhere = string.Format(@" (({0}) {1} ({2}))", sqlWhere1, linkOperator, sqlWhere2);
            }
            else
            {
                sqlWhere = sqlWhere1;
            }

            // Construir la consulta final
            string sqlStatement = string.Format(@"{0} {1} WHERE {2} {3} ORDER BY P.CodigoSisCat",
                                              sqlBase,
                                              extraFrom,
                                              sqlFiltro,
                                              (!string.IsNullOrEmpty(sqlWhere) ? "AND " + sqlWhere : ""));

            return await this.ExecuteQueryAsync(sqlStatement, null);
        }

        private string BuildWhereClauseForCriteria(AdvancedFilterCriteria criteria, out string extraFrom)
        {
            extraFrom = "";
            string sqlWhere = "";
            bool isString = false;

            switch (criteria.Field)
            {
                case SearchField.None:
                    return "";

                case SearchField.Codes:
                    sqlWhere = "(P.CodigoSisCat {0} OR P.CodigoSisCat_SCN4 {0} OR P.NCIneter {0} OR P.MPIneter {0})";
                    isString = true;
                    break;

                case SearchField.Address:
                    sqlWhere = "P.Direccion_Comun {0}";
                    isString = true;
                    break;

                case SearchField.Contributor:
                    sqlWhere = "(C.Identificacion {0} OR C.PROPIETARIO {0})";
                    isString = true;
                    break;

                case SearchField.Owner:
                    extraFrom = @" CROSS APPLY(SELECT TOP 1 * FROM LNK_Propiedades_Propietarios LNK WHERE LNK.IdPropiedad = P.Id) LNK
                                          INNER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES OC ON LNK.IdPropietario = OC.IDPROPIETARIO";
                    sqlWhere = "(OC.Identificacion {0} OR OC.PROPIETARIO {0})";
                    isString = true;
                    break;

                case SearchField.LandArea:
                    extraFrom = @" INNER JOIN PD_DatosTerreno DT ON DT.IdPropiedad = P.Id";
                    sqlWhere = "(DT.Superficie_Cartografica {0} OR DT.Superficie_Legal {0})";
                    isString = false;
                    break;

                case SearchField.BuiltArea:
                    extraFrom = @" CROSS APPLY (SELECT SUM(SuperficieConstruida) AS SupTotal FROM ED_Edificaciones E WHERE E.IdPropiedad = P.Id) E";
                    sqlWhere = "E.SupTotal {0}";
                    isString = false;
                    break;

                case SearchField.IBIValue:
                    extraFrom = @" INNER JOIN VCalc_IBI I ON I.IdPropiedad = P.Id";
                    sqlWhere = "I.IBI {0}";
                    isString = false;
                    break;
            }

            // Construir la parte del operador según el tipo de criterio
            string apostrofes = isString ? "'" : "";
            string operand = "";

            switch (criteria.Operator)
            {
                case FilterOperator.Equal:
                    operand = string.Format(@" = {0}{1}{0}", apostrofes, criteria.Value1);
                    break;

                case FilterOperator.GreaterThan:
                    operand = string.Format(@" > {0}{1}{0}", apostrofes, criteria.Value1);
                    break;

                case FilterOperator.LessThan:
                    operand = string.Format(@" < {0}{1}{0}", apostrofes, criteria.Value1);
                    break;

                case FilterOperator.Between:
                    operand = string.Format(@" BETWEEN {0}{1}{0} AND {0}{2}{0}", apostrofes, criteria.Value1, criteria.Value2);
                    break;

                case FilterOperator.Like:
                    operand = string.Format(@" LIKE '%{0}%'", criteria.Value1);
                    break;
            }

            return string.Format(sqlWhere, operand);
        }
    }
}

