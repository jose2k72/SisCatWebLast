using Microsoft.Data.SqlClient;
using SisCatV5Api.DapperQueries;
using System;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using System.Data;
using System.Globalization;
using System.Threading;
using static Slapper.AutoMapper;
using Entities.Models;
using Entities.NonPersistentTypes;

namespace SisCatV5Api.DapperQueries
{
    //Retorna la información que se mostrara en el searchResults grid
    public static partial class SearchQueries
    {
        // Integra todos los criterios de busqueda en una sola query
        // Contrato: Codigos completos
        public static IEnumerable<myTypes.clsEncontradas>? ExactSearchPropiedad(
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
            if (distrito != null) { sqlFilter += string.Format(@" Distrito = {0}", distrito); }
            if (barrio != null) { sqlFilter += string.Format(@" AND IdBarrio = {0}", barrio); }
            if (annoFiscalInicial != null && annoFiscalFinal != null)
            {
                sqlFilter += string.Format(@" AND AnnoFiscal BETWEEN {0} AND {1}", annoFiscalInicial, annoFiscalFinal);
            }
            else if (annoFiscalInicial != null) { sqlFilter += string.Format(@" AND AnnoFiscal = {0}", annoFiscalInicial); }
            //else //anno final solo no tiene sentido , se ignora

            if (!string.IsNullOrEmpty(sqlFilter))
            {
                if (sqlFilter.Substring(0, 4) == " AND") sqlFilter = sqlFilter.Substring(4, sqlFilter.Length - 4);
            }

            // Criterios de busqueda de propiedad
            // Si se suministra un siscat, el resto no importa, es unico y representa a la propiedad
            if (siscat != null) sqlSearch = string.Format(@" CodigoSisCat = '{0}'", siscat);
            else if (siscat4 != null)
            {
                // Si se busca por siscat4, tambien pudiera combinarse con alguno de los ineter o el nap, por inconsistencias historicas no se garantiza unicidad
                sqlSearch = string.Format(@" CodigoSisCat_SCN4 = '{0}'", siscat4);
                if (MP != null) sqlSearch += string.Format(@" AND MPIneter = '{0}'", MP);
                else if (NC != null) sqlSearch += string.Format(@" AND NCIneter = '{0}'", NC);
                else if (NAP != null) sqlSearch += string.Format(@" AND NAP = '{0}'", NAP);
            }
            else if (NC != null)
            {
                //dada la supuesta unicidad del NC se buscaria solo, sin NAP ni MP
                sqlSearch = string.Format(@" NCIneter = '{0}'", NC);
            }
            else if (MP != null)
            {
                //dada la supuesta unicidad del MP se buscaria solo, sin NAP ni MP
                sqlSearch = string.Format(@" MPIneter = '{0}'", MP);
            }
            else if (NAP != null)
            {
                //dada la supuesta unicidad del NC se buscaria solo, sin NAP ni MP
                sqlSearch = string.Format(@" NAP = '{0}'", NAP);
            }

            // El tratamiento de la direccion puede ser mas sofisticado, por ejemplo buscando palabras aisladas y no todo con un LIKE
            // pero esperemos a presentarlo a los de ventanilla para pasar ese trabajo (YAGNI)
            sqlSearch += (direccion == null ? "" : string.Format(@" AND Direccion_comun LIKE '%{0}%' ", direccion));

            //Si se permite combinar codigos con direccion, puede sobrar AND inicial cuando no hay codigos
            if (!string.IsNullOrEmpty(sqlSearch))
            {
                if (sqlSearch.Substring(0, 4) == " AND") sqlSearch = sqlSearch.Substring(4, sqlSearch.Length - 4);
            }

            try
            {
                var sqlStmt = string.Format(@" ({0}) AND ({1})", sqlFilter, sqlSearch);
                // Removing leading or tailing ANDs
                if (sqlStmt.Substring(0, 4) == " AND") sqlStmt = sqlStmt.Substring(4, sqlStmt.Length - 4);
                if (sqlStmt.Substring(sqlStmt.Length - 4, 4) == " AND") sqlStmt = sqlStmt.Substring(0, sqlStmt.Length - 4);
                if (string.IsNullOrEmpty(sqlStmt)) return null;

                sqlStmt = string.Format(@"
                            SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.AnnoFiscal, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.NAP
                                , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente
                            FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO 
                            WHERE {0}", sqlStmt);

                IEnumerable<myTypes.clsEncontradas>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<myTypes.clsEncontradas>(sqlStmt);
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("ExactSearchAll", string.Format(@"Falló al buscar propiedades {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        // Similar a anterior pero busquedas no exactas (LIKE en lugar de = en los criterios de busqueda)
        public static IEnumerable<myTypes.clsEncontradas>? LikeSearchPropiedad(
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

            try
            {
                var sqlStmt = string.Format(@" ({0}) AND ({1})", sqlFilter, sqlSearch);
                // Removing leading or tailing ANDs
                if (sqlStmt.Substring(0, 4) == " AND") sqlStmt = sqlStmt.Substring(4, sqlStmt.Length - 4);
                if (sqlStmt.Substring(sqlStmt.Length - 4, 4) == " AND") sqlStmt = sqlStmt.Substring(0, sqlStmt.Length - 4);
                if (string.IsNullOrEmpty(sqlStmt)) return null;

                sqlStmt = string.Format(@"
                            SELECT P.Id, P.CodigoSisCat, P.AnnoFiscal, P.CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.NAP, (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado), C.PROPIETARIO
                            FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO 
                            WHERE {0}", sqlStmt);

                IEnumerable<myTypes.clsEncontradas>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<myTypes.clsEncontradas>(sqlStmt);
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("likeSearchPropiedad", string.Format(@"Falló al buscar propiedades {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<myTypes.clsEncontradas>? SearchPropiedadPorContribuyente(
            //contrib a buscar
            string? nombre, string? identificacion
            //Condiciones de filtro para delimitar espacio de busqueda
            , int? annoFiscalInicial, int? annoFiscalFinal, int? estado
            // para bitacora y permisos
            , string? userId)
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

                IEnumerable<myTypes.clsEncontradas>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<myTypes.clsEncontradas>(sqlStmt);
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("ExactSearchAll", string.Format(@"Falló al buscar propiedades de {0}/{1}. Error {2}", identificacion, nombre, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<myTypes.clsEncontradas>? SearchPropiedadPorPropietario(
                //contrib a buscar
                string? nombre, string? identificacion
                //Condiciones de filtro para delimitar espacio de busqueda
                , int? annoFiscalInicial, int? annoFiscalFinal, int? estado
                // para bitacora y permisos
                , string? userId)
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

                IEnumerable<myTypes.clsEncontradas>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<myTypes.clsEncontradas>(sqlStmt);
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("ExactSearchAll", string.Format(@"Falló al buscar propiedades de {0}/{1}. Error {2}", identificacion, nombre, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<myTypes.clsEncontradas>? SearchPropiedadPorContribyenteORPropietario(
        //contrib a buscar
        string? nombre, string? identificacion
        //Condiciones de filtro para delimitar espacio de busqueda
        , int? annoFiscalInicial, int? annoFiscalFinal, int? estado
        // para bitacora y permisos
        , string? userId)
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

                IEnumerable<myTypes.clsEncontradas>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<myTypes.clsEncontradas>(sqlStmt);
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("ExactSearchAll", string.Format(@"Falló al buscar propiedades de {0}/{1}. Error {2}", identificacion, nombre, ex.Message), userId.ToString());
                return null;
            }
        }

        //Retorna la informacion que se mostrara en la seccion previewProterty
        public static myTypes.clsPreviewPropiedad? GetPropiedadPreview(int id, string? userId)
        {
            try
            {
                myTypes.clsPreviewPropiedad? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<myTypes.clsPreviewPropiedad?>(string.Format(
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
                        WHERE P.Id = {0}", id)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedadPreview", string.Format(@"Falló al leer datos resumen de propiedad {0}. Error {1}", id, ex.Message), userId.ToString());
                return null;
            }
        }

        //Retorna la informacion que se mostrara en la seccion de Certificados Catastrales (de momento solo version desktop)
        public static myTypes.clsCertificadosINETERPreview? GetCCEmitidoPreview(string? NumTransaccion, string? userId)
        {
            try
            {
                myTypes.clsCertificadosINETERPreview? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<myTypes.clsCertificadosINETERPreview?>(string.Format(
                        @"SELECT TOP 1 NumeroTransaccion, NumeroCertificado, CONVERT(VARCHAR, FechaEmision) AS FechaEmision, ObjTramite, NC_Matriz, MapaParcela_Matriz, NC_Nueva, MapaParcela_Nueva
                            , Area_Matriz, Area_Nueva, CASE WHEN LEN(ISNULL(Direccion_Matriz, '')) > LEN(ISNULL(Direccion_Nueva, ''))  THEN Direccion_Matriz ELSE Direccion_Nueva END AS Direccion,
                            (SELECT STUFF((SELECT N'; ' + 'ID:' + IE.IdentificacionA + '-' + IE.Adquirente
                                                        FROM SUAM.TBL_CERTIFICADOS_EMITIDOS_INETER IE2
                                                        WHERE IE2.NumeroTransaccion = IE.NumeroTransaccion FOR xml path(''), type ).value('text()[1]', 'nvarchar(max)'), 1, 2, N'')) AS Adquirientes,
                                (SELECT STUFF((SELECT DISTINCT N'; ' + 'ID:' + IE.Identificacione + '-' + IE.Enajenante
                                                        FROM SUAM.TBL_CERTIFICADOS_EMITIDOS_INETER IE2
                                                        WHERE IE2.NumeroTransaccion = IE.NumeroTransaccion FOR xml path(''), type).value('text()[1]', 'nvarchar(max)'), 1, 2, N'')) AS Enajenantes,
                                DRFinca, DRNAP, DRAsiento, Nota
                        FROM SUAM.TBL_CERTIFICADOS_EMITIDOS_INETER IE
                        WHERE NumeroTransaccion = '{0}'", NumTransaccion)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("clsCertificadosINETERInfo", string.Format(@"Falló al leer datos de CC {0}. Error {1}", NumTransaccion, ex.Message), userId.ToString());
                return null;
            }
        }

        public static myTypes.clsCertificadosINETERPreview? GetCCInscritoPreview(string? NumTransaccion, string? userId)
        {
            try
            {
                myTypes.clsCertificadosINETERPreview? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<myTypes.clsCertificadosINETERPreview?>(string.Format(
                        @"SELECT TOP 1 NumeroTransaccion, NumeroCertificado, CONVERT(VARCHAR, FechaEmision) AS FechaEmision, ObjTramite, NC_Matriz, MapaParcela_Matriz, NC_Nueva, MapaParcela_Nueva
                            , Area_Matriz, Area_Nueva, CASE WHEN LEN(ISNULL(Direccion_Matriz, '')) > LEN(ISNULL(Direccion_Nueva, ''))  THEN Direccion_Matriz ELSE Direccion_Nueva END AS Direccion,
                            (SELECT STUFF((SELECT N'; ' + 'ID:' + IE.IdentificacionA + '-' + IE.Adquirente
                                                        FROM SUAM.TBL_CERTIFICADOS_INSCRITOS_INETER IE2
                                                        WHERE IE2.NumeroTransaccion = IE.NumeroTransaccion FOR xml path(''), type ).value('text()[1]', 'nvarchar(max)'), 1, 2, N'')) AS Adquirientes,
                                (SELECT STUFF((SELECT DISTINCT N'; ' + 'ID:' + IE.Identificacione + '-' + IE.Enajenante
                                                        FROM SUAM.TBL_CERTIFICADOS_INSCRITOS_INETER IE2
                                                        WHERE IE2.NumeroTransaccion = IE.NumeroTransaccion FOR xml path(''), type).value('text()[1]', 'nvarchar(max)'), 1, 2, N'')) AS Enajenantes,
                                DRFinca, DRNAP, DRAsiento, Nota
                        FROM SUAM.TBL_CERTIFICADOS_INSCRITOS_INETER IE
                        WHERE NumeroTransaccion = '{0}'", NumTransaccion)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetCCInscritoPreview", string.Format(@"Falló al leer datos de CC {0}. Error {1}", NumTransaccion, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<myTypes.clsCertificadosINETERSearchInfo>? GetCCPropiedad(string? NC, string? userId)
        {
            if (string.IsNullOrEmpty(NC)) return null;
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    var result = sqlConnection.Query<myTypes.clsCertificadosINETERSearchInfo>(string.Format(@"
                            SELECT NumeroTransaccion, NumeroCertificado, CONVERT(VARCHAR, FechaEmision) AS FechaEmision, ObjTramite, NC_Matriz, MapaParcela_Matriz, NC_Nueva, MapaParcela_Nueva
	                            , Area_Matriz, Area_Nueva, CASE WHEN LEN(ISNULL(Direccion_Matriz, '')) > LEN(ISNULL(Direccion_Nueva, ''))  THEN Direccion_Matriz ELSE Direccion_Nueva END AS Direccion
	                            , Enajenante, Adquirente, DRFinca, DRNAP, DRAsiento, Nota
                            FROM SUAM.TBL_CERTIFICADOS_EMITIDOS_INETER IE
                            WHERE NC_Nueva = '{0}'
                            ORDER BY FechaEmision DESC", NC));
                    return result;
                }
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("ExactSearchAll", string.Format(@"Falló al buscar certificados de propiedad con NC {0}. Error {1}", NC, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<myTypes.clsEncontradas>? SearchPropiedades(
            string? connectionString,
            string? direccion, int? annoFiscalInicial, int? annoFiscalFinal, int? distrito, int? barrio, int? manzana, string? userId)
        {
            // Retorna las propiedades que cumplan con el filtro de los años y un cierto estado (o todos) pertenecientes a un barrio, a una manzana y/o asociadas a una cierta direccion

            string sqlFilter = string.Empty;

            // Condicines de filtrado. Delimita espacio de busqueda y pueden combinarse todos
            if (distrito != null) { sqlFilter += string.Format(@" Distrito = {0}", distrito); }
            if (barrio != null) { sqlFilter += string.Format(@" AND IdBarrio = {0}", barrio); }
            if (manzana != null) { sqlFilter += string.Format(@" AND IdManzana = {0}", manzana); }
            if (annoFiscalInicial != null && annoFiscalFinal != null && annoFiscalFinal != annoFiscalInicial) //hay dos annos!
            {
                sqlFilter += string.Format(@" AND AnnoFiscal BETWEEN {0} AND {1}", annoFiscalInicial, annoFiscalFinal);
            }
            else if (annoFiscalInicial != null) { sqlFilter += string.Format(@" AND AnnoFiscal = {0}", annoFiscalInicial); }
            //else //anno final solo no tiene sentido , se ignora

            if (!string.IsNullOrEmpty(sqlFilter))
            {
                if (sqlFilter.Substring(0, 4) == " AND") sqlFilter = sqlFilter.Substring(4, sqlFilter.Length - 4);
            }

            // El tratamiento de la direccion puede ser mas sofisticado, por ejemplo buscando palabras aisladas y no todo con un LIKE
            // pero esperemos a presentarlo a los de ventanilla para pasar ese trabajo (YAGNI)
            sqlFilter += (direccion == null ? "" : string.Format(@" Direccion_comun LIKE '%{0}%' ", direccion));

            try
            {
                //if (sqlStmt.Substring(0, 4) == " AND") sqlStmt = sqlStmt.Substring(4, sqlStmt.Length - 4);
                //if (sqlStmt.Substring(sqlStmt.Length - 4, 4) == " AND") sqlStmt = sqlStmt.Substring(0, sqlStmt.Length - 4);
                if (string.IsNullOrEmpty(sqlFilter)) return null;

                var sqlStmt = string.Format(@"
                            SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.AnnoFiscal, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.NAP
                                , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente
                            FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO 
                            WHERE {0}", sqlFilter);

                Console.WriteLine(sqlStmt);
                IEnumerable<myTypes.clsEncontradas>? result = null;
                using (var sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<myTypes.clsEncontradas>(sqlStmt, null,null,true,160);
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("SearchPropiedades", string.Format(@"Falló al buscar propiedades. Error {0}", ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<myTypes.clsEstadisticasResumen>? GetEstadisticas(List<int> propiedades, string? userId)
        {
            // Estadisticas de una lista de Id de propiedades
            if (propiedades == null) return null;

            var csvProps = string.Join(",", propiedades);

            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    var result = sqlConnection.Query<myTypes.clsEstadisticasResumen>(string.Format(@"
                            SELECT COUNT(*), SUM(IBI), MIN(IBI), MAX(IBI), AVG(IBI), STDEV(IBI), VAR(IBI)
                            FROM VCALC_IBI I
                            WHERE I.IDPROPIEDAD IN ( {0} )", csvProps));
                    return result;
                }
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetEstadisticas", string.Format(@"Falló al calcular etadisticas de propiedades. Error {0}", ex.Message), userId.ToString());
                return null;
            }
        }

        // Restriccion: barrio y manzana, ambos NO PUEDEN SER NULL simultaneamente
        public static IEnumerable<myTypes.clsEstadisticasResumen>? GetEstadisticasBarrio(
            string? connectionString,
            int? annoFiscalInicial, int? annoFiscalFinal, int? barrio, int? manzana, string? userId)
        {
            // Esatdisticas de todas las propiedades de un barrio o manzana en un intervalo de annos fiscales
            string sqlFilter = string.Empty;

            if (barrio == null && manzana == null) return null;  //Sin el barrio se estaria consultando la estadistica de TODA la BD y eso no es necesario

            if (barrio != null) { sqlFilter += string.Format(@" AND P.IdBarrio = {0}", barrio); }
            if (manzana != null) { sqlFilter += string.Format(@" AND P.IdManzana = {0}", manzana); }
            if (annoFiscalInicial != null && annoFiscalFinal != null && annoFiscalFinal != annoFiscalInicial) //hay dos annos!
            {
                sqlFilter += string.Format(@" AND P.AnnoFiscal BETWEEN {0} AND {1}", annoFiscalInicial, annoFiscalFinal);
            }
            else if (annoFiscalInicial != null) { sqlFilter += string.Format(@" AND P.AnnoFiscal = {0}", annoFiscalInicial); }
            if (!string.IsNullOrEmpty(sqlFilter))
            {
                if (sqlFilter.Substring(0, 4) == " AND") sqlFilter = sqlFilter.Substring(4, sqlFilter.Length - 4);
            }
            else return null; //Sin filtros no hace nada

            try
            {
                using (var sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string query = string.Format(@"
                            SELECT 'IBI' AS Item, COUNT(*) AS Cantidad, SUM(IBI) AS Total, MIN(IBI) AS Minimo, MAX(IBI) AS Maximo
                                , AVG(IBI) AS Promedio, STDEV(IBI) AS DevEstandar, VAR(IBI) AS Varianza
                            FROM PD_PROPIEDADES P
                                INNER JOIN VCALC_IBI I ON I.IDPropiedad = P.Id
                            WHERE {0} AND I.IBI > 0
                            UNION
                            SELECT 'IBI POTENCIAL' AS Item, COUNT(*) AS Cantidad, SUM(Valor_Catastral*0.8*0.01) AS Total, MIN(Valor_Catastral*0.8*0.01) AS Minimo, MAX(Valor_Catastral*0.8*0.01) AS Maximo
                                , AVG(Valor_Catastral*0.8*0.01) AS Promedio, STDEV(Valor_Catastral*0.8*0.01) AS DevEstandar, VAR(Valor_Catastral*0.8*0.01) AS Varianza
                            FROM PD_PROPIEDADES P
                                INNER JOIN VCALC_IBI I ON I.IDPropiedad = P.Id
                            WHERE {0} ", sqlFilter);
                    Console.WriteLine(query);
                    var result = sqlConnection.Query<myTypes.clsEstadisticasResumen>(query);
                    return result;
                }
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetEstadisticasBarrio", string.Format(@"Falló al buscar estadísticas de barrio/manzana {0} {1}. Error {2}"
                    , barrio, manzana, ex.Message), userId);
                return null;
            }
        }

    }
}
